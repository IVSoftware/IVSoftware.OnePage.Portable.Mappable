$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
public static class WinFormsSizingProbe {
    [StructLayout(LayoutKind.Sequential)] public struct Rect { public int Left, Top, Right, Bottom; }
    [DllImport("user32.dll")] public static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr window, out Rect rect);
    [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr window, out Rect rect);
    [DllImport("user32.dll")] public static extern uint GetDpiForWindow(IntPtr window);
    [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr window, IntPtr hdc, uint flags);
}
'@
[void][WinFormsSizingProbe]::SetThreadDpiAwarenessContext([IntPtr](-4))
$taskBuilds = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'build-results.json') -Raw | ConvertFrom-Json
$taskSavedMaui = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'maui-reference.json') -Raw | ConvertFrom-Json
$taskResults = @()
$taskFailed = $false
foreach ($taskComponent in 'Prisma','Clickables','Deck','NavSearchBar','Views') {
    try {
        if ($null -eq $taskBuilds.$taskComponent -or $taskBuilds.$taskComponent -ne 0) { throw 'A successful build is required before launch.' }
        $taskMauiName = 'IVSoftware.OnePage.Maui.' + $taskComponent + '.Demo'
        $taskMauiProcesses = @(Get-Process -Name $taskMauiName -ErrorAction SilentlyContinue)
        if ($taskMauiProcesses.Count -gt 1) { throw 'Multiple MAUI windows were preserved for review.' }
        $taskMaui = if ($taskMauiProcesses.Count) { $taskMauiProcesses[0] } else { $null }
        $taskReference = @($taskSavedMaui.References | Where-Object Component -eq $taskComponent)
        if (!$taskMaui -and ($taskSavedMaui.Machine -ne $env:COMPUTERNAME -or $taskReference.Count -ne 1)) { throw 'A live MAUI window or a captured reference on this machine is required.' }
        $taskDemo = 'IVSoftware.OnePage.WinForms.' + $taskComponent + '.Demo'
        $taskExisting = @(Get-Process -Name $taskDemo -ErrorAction SilentlyContinue)
        if ($taskExisting.Count -gt 1) { throw 'Existing instances were preserved for review.' }
        $taskRepo = if ($taskComponent -eq 'Prisma') { 'IVSoftware.OnePage.Portable.Mappable' } else { 'IVSoftware.OnePage.WinForms.' + $taskComponent }
        $taskOutput = Join-Path 'D:\Codex\IVSoftware\Quatch' ($taskRepo + '\' + $taskDemo + '\bin\Debug\net10.0-windows')
        $taskExe = Join-Path $taskOutput ($taskDemo + '.exe'); if ($taskExisting.Count -and $taskExisting[0].Path -ne $taskExe) { throw 'An existing executable outside the verified output was preserved.' }; $taskProcess = if ($taskExisting.Count) { $taskExisting[0] } else { Start-Process -FilePath $taskExe -WorkingDirectory $taskOutput -PassThru }
        $taskDeadline = [DateTime]::UtcNow.AddSeconds(45)
        do {
            Start-Sleep -Milliseconds 500
            $taskProcess.Refresh()
            if ($taskProcess.HasExited) { throw ('Startup exited with code ' + $taskProcess.ExitCode) }
        } while ($taskProcess.MainWindowHandle -eq 0 -and [DateTime]::UtcNow -lt $taskDeadline)
        if ($taskProcess.MainWindowHandle -eq 0) { throw 'A startup window was not verified; the process was left untouched.' }
        Start-Sleep -Milliseconds 750
        $taskProcess.Refresh()
        if ($taskProcess.HasExited -or !$taskProcess.Responding) { throw 'The demo did not remain running and responsive.' }
        $taskWinBounds = [WinFormsSizingProbe+Rect]::new()
        $taskMauiBounds = [WinFormsSizingProbe+Rect]::new()
        $taskClient = [WinFormsSizingProbe+Rect]::new()
        if (![WinFormsSizingProbe]::GetWindowRect($taskProcess.MainWindowHandle, [ref]$taskWinBounds)) { throw 'Cannot measure the WinForms window.' }
        if ($taskMaui) {
            if (![WinFormsSizingProbe]::GetWindowRect($taskMaui.MainWindowHandle, [ref]$taskMauiBounds)) { throw 'Cannot measure the MAUI window.' }
        } else {
            $taskMauiBounds.Right = $taskReference[0].Width
            $taskMauiBounds.Bottom = $taskReference[0].Height
        }
        if (![WinFormsSizingProbe]::GetClientRect($taskProcess.MainWindowHandle, [ref]$taskClient)) { throw 'Cannot measure the WinForms client area.' }
        $taskDpi = [WinFormsSizingProbe]::GetDpiForWindow($taskProcess.MainWindowHandle)
        $taskMauiDpi = if ($taskMaui) { [WinFormsSizingProbe]::GetDpiForWindow($taskMaui.MainWindowHandle) } else { $taskReference[0].Dpi }
        $taskWidth = $taskWinBounds.Right - $taskWinBounds.Left
        $taskHeight = $taskWinBounds.Bottom - $taskWinBounds.Top
        $taskMauiWidth = $taskMauiBounds.Right - $taskMauiBounds.Left
        $taskMauiHeight = $taskMauiBounds.Bottom - $taskMauiBounds.Top
        $taskClientWidth = $taskClient.Right - $taskClient.Left
        $taskClientHeight = $taskClient.Bottom - $taskClient.Top
        $taskPassed = $taskDpi -eq $taskMauiDpi -and $taskWidth -eq $taskMauiWidth -and $taskHeight -eq $taskMauiHeight -and $taskClientWidth -eq [Math]::Round(360*$taskDpi/96) -and $taskClientHeight -eq [Math]::Round(640*$taskDpi/96)
        $taskImage = [Drawing.Bitmap]::new($taskWidth, $taskHeight)
        $taskGraphics = [Drawing.Graphics]::FromImage($taskImage)
        try {
            $taskHdc = $taskGraphics.GetHdc()
            try { $taskCaptured = [WinFormsSizingProbe]::PrintWindow($taskProcess.MainWindowHandle, $taskHdc, 2) }
            finally { $taskGraphics.ReleaseHdc($taskHdc) }
            if (!$taskCaptured) { throw 'Window capture failed; the running demo was left untouched.' }
            $taskImage.Save((Join-Path $PSScriptRoot ($taskComponent + '.png')), [Drawing.Imaging.ImageFormat]::Png)
        } finally { $taskGraphics.Dispose(); $taskImage.Dispose() }
        $taskReferenceMode = if ($taskMaui) { 'Live' } else { 'Captured' }
        $taskResult = [pscustomobject]@{ Component=$taskComponent; Machine=$env:COMPUTERNAME; Passed=$taskPassed; Dpi=$taskDpi; ClientWidth=$taskClientWidth; ClientHeight=$taskClientHeight; WinFormsWidth=$taskWidth; WinFormsHeight=$taskHeight; MauiWidth=$taskMauiWidth; MauiHeight=$taskMauiHeight; ReferenceMode=$taskReferenceMode; ProcessId=$taskProcess.Id; Responding=$taskProcess.Responding }
        $taskResults += $taskResult
        $taskResult | ConvertTo-Json -Compress | Write-Output
        if (!$taskPassed) { $taskFailed = $true }
    }
    catch {
        $taskFailed = $true
        $taskResults += [pscustomobject]@{ Component=$taskComponent; Passed=$false; Error=$_.Exception.Message }
        Write-Output ($taskComponent + ': ' + $_.Exception.Message)
    }
    $taskResults | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $PSScriptRoot 'rts-results.json')
}
if ($taskFailed) { exit 1 }
