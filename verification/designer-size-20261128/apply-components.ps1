$ErrorActionPreference = 'Stop'
$taskRoot = 'D:\Codex\IVSoftware\Quatch'
$taskOldShown = @'
        /// Matches MAUI's DPI-scaled 360 × 640 viewport, then centers the window.
        /// </summary>
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            const int viewportWidth = 360;
            const int viewportHeight = 640;
            var scale = DeviceDpi / 96d;
            if (scale <= 0)
                scale = 1;

            // Apply the logical-to-physical conversion once, after startup placement.
            ClientSize = new Size(
                (int)Math.Round(viewportWidth * scale),
                (int)Math.Round(viewportHeight * scale));

            var workArea = Screen.FromControl(this).WorkingArea;
            var width = Math.Min(Width, workArea.Width);
            var height = Math.Min(Height, workArea.Height);
            Bounds = new Rectangle(workArea.Left + (workArea.Width - width) / 2,
                workArea.Top + (workArea.Height - height) / 2, width, height);
        }
'@
$taskNewShown = @'
        /// Centers the window without changing its designer-owned size.
        /// </summary>
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            var workArea = Screen.FromControl(this).WorkingArea;
            Location = new Point(
                workArea.Left + Math.Max(0, (workArea.Width - Width) / 2),
                workArea.Top + Math.Max(0, (workArea.Height - Height) / 2));
        }
'@
$taskEdits = @()
foreach ($taskComponent in 'Clickables','Deck','NavSearchBar','Views') {
    $taskDemo = 'IVSoftware.OnePage.WinForms.'+$taskComponent+'.Demo'
    $taskFolder = Join-Path $taskRoot ('IVSoftware.OnePage.WinForms.'+$taskComponent+'\'+$taskDemo)
    $taskFormPath = Join-Path $taskFolder 'Form1.cs'
    $taskDesignerPath = Join-Path $taskFolder 'Form1.Designer.cs'
    $taskForm = [IO.File]::ReadAllText($taskFormPath).Replace("`r`n","`n")
    $taskDesigner = [IO.File]::ReadAllText($taskDesignerPath).Replace("`r`n","`n")
    if ($taskForm -match '\[Agent\(' -or $taskDesigner -match '\[Agent\(') { throw "Review newly added Agent annotations before editing $taskDemo." }
    if (!$taskForm.Contains($taskOldShown) -or !$taskDesigner.Contains('AutoScaleMode = AutoScaleMode.None;') -or !$taskDesigner.Contains('ClientSize = new Size(390, 700);') -or $taskDesigner.Contains('SuspendLayout();')) { throw "Unexpected source in $taskDemo; no files have been changed." }
    $taskForm = $taskForm.Replace($taskOldShown,$taskNewShown)
    $taskDesigner = $taskDesigner.Replace('components = new System.ComponentModel.Container();',"components = new System.ComponentModel.Container();`n            SuspendLayout();").Replace('AutoScaleMode = AutoScaleMode.None;','AutoScaleMode = AutoScaleMode.Dpi;').Replace('ClientSize = new Size(390, 700);','ClientSize = new Size(360, 640);')
    $taskTextPattern = '(?m)^(            Text = "[^"\n]*";)$'
    if ([regex]::Matches($taskDesigner,$taskTextPattern).Count -ne 1) { throw "Unexpected designer title declaration in $taskDemo; no files have been changed." }
    $taskDesigner = [regex]::Replace($taskDesigner,$taskTextPattern,('$1'+"`n            ResumeLayout(false);"))
    $taskEdits += [pscustomobject]@{ Path=$taskFormPath; Text=$taskForm }
    $taskEdits += [pscustomobject]@{ Path=$taskDesignerPath; Text=$taskDesigner }
}
foreach ($taskEdit in $taskEdits) {
    [IO.File]::WriteAllText($taskEdit.Path,$taskEdit.Text.Replace("`n","`r`n"),[Text.UTF8Encoding]::new($false))
    Write-Output ('Updated '+$taskEdit.Path)
}
