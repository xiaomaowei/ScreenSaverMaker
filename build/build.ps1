param([ValidateSet('Debug','Release')][string]$Configuration='Release')
dotnet restore "$PSScriptRoot\..\VideoScreensaverBuilder.sln"
if ($LASTEXITCODE -eq 0) { dotnet build "$PSScriptRoot\..\VideoScreensaverBuilder.sln" -c $Configuration --no-restore }
