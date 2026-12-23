param([string]$CommitMsgFile)

if (-not (Test-Path $CommitMsgFile)) {
    Write-Host "Arquivo de mensagem não encontrado: $CommitMsgFile" -ForegroundColor Red
    exit 1
}

$firstLine = (Get-Content -Path $CommitMsgFile -TotalCount 1).Trim()
$pattern = '^(feat|fix|chore|docs|style|refactor|perf|test|build|ci|revert|hotfix)(\([a-z0-9._/-]+\))?!?: .+'


if ($firstLine -notmatch $pattern) {
    Write-Host "Commit bloqueado: use feat:, refactor: ou hotfix: (ex.: feat(shipping): add quotes)" -ForegroundColor Red
    exit 1
}
