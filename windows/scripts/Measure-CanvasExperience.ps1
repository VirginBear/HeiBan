[CmdletBinding(DefaultParameterSetName='Capture')]
param(
    [Parameter(Mandatory,ParameterSetName='Capture')][string]$Executable,
    [Parameter(Mandatory,ParameterSetName='Review')][string]$Report,
    [Parameter(Mandatory)][ValidateSet('Main','Screen')][string]$Canvas,
    [string]$Baseline
)
$ErrorActionPreference='Stop'
if($PSCmdlet.ParameterSetName -eq 'Capture'){
    $Report=Join-Path (Split-Path (Resolve-Path -LiteralPath $Executable).Path) ("input-latency-$Canvas-"+(Get-Date -Format 'yyyyMMdd-HHmmss')+'.json')
    Write-Host "Use only the $Canvas canvas. Draw 20 strokes, hold each shape 5 times, switch tools 30 times, erase 10 times across ink. Close the app normally."
    & (Join-Path $PSScriptRoot '../HeiBan.Windows/Packaging/Collect-InputLatency.ps1') -Executable $Executable -Output $Report
}
function Read-StageReport([string]$Path) {
    $data=Get-Content -LiteralPath $Path -Raw -Encoding UTF8 | ConvertFrom-Json
    if(!$data.stages){throw 'No stage data in report.'}
    $map=@{}
    foreach($stage in $data.stages){$map[$stage.stage]=$stage}
    return $map
}
$stages=Read-StageReport $Report
$old=if($Baseline){Read-StageReport $Baseline}else{@{}}
# Targets are candidate budgets for this scenario, not a hardware guarantee.
$targets=[ordered]@{}
if($Canvas -eq 'Main'){
    $targets.PointerBatchToPresent=@(200,16.7)
    $targets.ToolSwitch=@(25,16.7)
}else{
    $targets.ScreenInkToPresent=@(200,16.7)
    $targets.ScreenToolSwitch=@(25,16.7)
}
$targets.HeldRecognition=@(16,3)
$targets.EraserStart=@(8,16.7)
$targets.EraserPreviewWait=@(20,33.4)
$targets.EraserCommit=@(8,16.7)
foreach($name in $targets.Keys){
    $min,$budget=$targets[$name]
    $stage=$stages[$name]
    $previous=$old[$name]
    $enough=$stage.retained -ge $min
    $status=if(!$enough){'INSUFFICIENT'}elseif($stage.p95Ms -gt $budget){'REVIEW'}else{'OK'}
    [pscustomobject]@{
        Stage=$name
        N=[int]$stage.retained
        Min=$min
        P50=if($stage.retained){[Math]::Round($stage.p50Ms,3)}
        P95=if($stage.retained){[Math]::Round($stage.p95Ms,3)}
        P99=if($stage.retained){[Math]::Round($stage.p99Ms,3)}
        BudgetMs=$budget
        DeltaP95=if($enough -and $previous.retained -ge $min){[Math]::Round($stage.p95Ms-$previous.p95Ms,3)}
        Status=$status
    }
}
