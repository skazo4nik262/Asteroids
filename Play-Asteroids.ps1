
Add-Type -AssemblyName System.Drawing
Add-Type -Path "$PSScriptRoot\bin\Release\net48\AsteroidsLibrary.dll"

$width = 1024
$height = 768

$rnd = New-Object System.Random
$engine = New-Object GameEngine([float]$width, [float]$height, $rnd)
$renderer = New-Object VectorRenderer

$form = New-Object System.Windows.Forms.Form
$form.Text = "Asteroids"
$form.ClientSize = New-Object System.Drawing.Size($width, $height)
$form.FormBorderStyle = [System.Windows.Forms.FormBorderStyle]::FixedSingle
$form.MaximizeBox = $false
$form.StartPosition = [System.Windows.Forms.FormStartPosition]::CenterScreen
$form.KeyPreview = $true

$prop = [System.Windows.Forms.Form].GetProperty("DoubleBuffered", [System.Reflection.BindingFlags]"NonPublic,Instance")
$prop.SetValue($form, $true, $null)

$form.Add_KeyDown({
    switch ($_.KeyCode) {
        {$_ -in 'Up', 'W'} { $engine.IsThrusting = $true }
        {$_ -in 'Left', 'A'} {$engine.IsTurningLeft = $true}
        {$_ -in 'Right', 'D'} {$engine.IsTurningRight = $true}
        'Space'{$engine.IsFiring = $true}
        'R' {if($engine.IsGameOver){$engine.Restart()}}
    }
    $_.SuppressKeyPress = $true
})

$form.Add_KeyUp({
    switch ($_.KeyCode) {
        {$_ -in 'Up', 'W'} { $engine.IsThrusting = $false }
        {$_ -in 'Left', 'A'} {$engine.IsTurningLeft = $false}
        {$_ -in 'Right', 'D'} {$engine.IsTurningRight = $false}
        'Space' {$engine.IsFiring = $false}
    }
})

$form.Add_Paint({
    $renderer.Render($_.Graphics, $engine, [float]$width, [float]$height)
})

$stopwatch = [System.Diagnostics.Stopwatch]::StartNew()
$script:lastTick = $stopwatch.ElapsedTicks
$freq = [double][System.Diagnostics.Stopwatch]::Frequency

$timer = New-Object System.Windows.Forms.Timer
$timer.Interval = 16
$timer.Add_Tick({
    $now = $stopwatch.ElapsedTicks
    $dt = ($now - $script:lastTick) / $freq
    $script:lastTick = $now

    if ($dt -gt 0.05) { $dt = 0.05}

    $engine.Update([float]$dt)
    $form.Invalidate()
})

$form.Add_FormClosed({
    $timer.Stop()
    $timer.Dispose()
    $renderer.Dispose()
})

$timer.Start()
[void]$form.ShowDialog()