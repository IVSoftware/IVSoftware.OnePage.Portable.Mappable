param([ValidateSet('Stop','Verify')][string]$Action)
$ErrorActionPreference = 'Stop'
$taskName = 'IVSoftware.OnePage.WinForms.Prisma.Demo'
$taskExisting = @(Get-Process -Name $taskName -ErrorAction SilentlyContinue)
if ($Action -eq 'Stop') {
    foreach ($taskProcess in $taskExisting) {
        if (!$taskProcess.CloseMainWindow() -or !$taskProcess.WaitForExit(10000)) { throw 'Prisma did not close normally; no forced termination was attempted.' }
    }
    exit 0
}
if ($taskExisting.Count) { throw 'An existing Prisma window was preserved; review before relaunching.' }
$taskOutput = 'D:\Codex\IVSoftware\Quatch\IVSoftware.OnePage.Portable.Mappable\IVSoftware.OnePage.WinForms.Prisma.Demo\bin\Debug\net10.0-windows'
$taskProcess = Start-Process -FilePath (Join-Path $taskOutput ($taskName+'.exe')) -WorkingDirectory $taskOutput -PassThru
$taskDeadline = [DateTime]::UtcNow.AddSeconds(45)
do {
    Start-Sleep -Milliseconds 500
    $taskProcess.Refresh()
    if ($taskProcess.HasExited) { throw ('Startup exited with code '+$taskProcess.ExitCode) }
} while ($taskProcess.MainWindowHandle -eq 0 -and [DateTime]::UtcNow -lt $taskDeadline)
if ($taskProcess.MainWindowHandle -eq 0) { throw 'Startup was not verified; the process was preserved.' }
Start-Sleep -Milliseconds 750
Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
public static class DesignerSizeProbe {
    [StructLayout(LayoutKind.Sequential)] public struct Rect { public int Left, Top, Right, Bottom; }
    [DllImport("user32.dll")] public static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr window, out Rect rect);
    [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr window, out Rect rect);
    [DllImport("user32.dll")] public static extern uint GetDpiForWindow(IntPtr window);
}
'@
[void][DesignerSizeProbe]::SetThreadDpiAwarenessContext([IntPtr](-4))
$taskClient = [DesignerSizeProbe+Rect]::new()
$taskOuter = [DesignerSizeProbe+Rect]::new()
if (![DesignerSizeProbe]::GetClientRect($taskProcess.MainWindowHandle,[ref]$taskClient)) { throw 'Cannot measure the client area.' }
if (![DesignerSizeProbe]::GetWindowRect($taskProcess.MainWindowHandle,[ref]$taskOuter)) { throw 'Cannot measure the window.' }
$taskDpi = [DesignerSizeProbe]::GetDpiForWindow($taskProcess.MainWindowHandle)
$taskResult = [pscustomobject]@{ Machine=$env:COMPUTERNAME; Dpi=$taskDpi; ClientWidth=$taskClient.Right; ClientHeight=$taskClient.Bottom; OuterWidth=$taskOuter.Right-$taskOuter.Left; OuterHeight=$taskOuter.Bottom-$taskOuter.Top; ProcessId=$taskProcess.Id; Responding=$taskProcess.Responding }
$taskResult | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $PSScriptRoot 'prisma-runtime.json')
$taskResult | ConvertTo-Json
if (!$taskProcess.Responding -or $taskClient.Right -ne [Math]::Round(360*$taskDpi/96) -or $taskClient.Bottom -ne [Math]::Round(640*$taskDpi/96)) { throw 'The designer baseline did not produce the expected runtime viewport.' }
