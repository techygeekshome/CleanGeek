$ErrorActionPreference = 'Stop'

# CleanGeek ships an Inno Setup installer. The package downloads it from the GitHub release for the
# matching tag and verifies it against a SHA-256 checksum rather than embedding the binary. Because
# nothing is embedded, this package must NOT contain a tools\VERIFICATION.txt - that file is only
# for packages that ship a binary inside the nupkg, and including one is what the USP 8.0.0
# submission was rejected for.
$packageArgs = @{
  packageName    = 'cleangeek'
  fileType       = 'exe'
  url            = 'https://github.com/techygeekshome/CleanGeek/releases/download/v1.1.0/CleanGeekSetup.exe'
  checksum       = 'f2a1ace67ca2d1b72523f4a6ac625fc6f3b2f0dfd31af396f2187631fa397998'
  checksumType   = 'sha256'
  silentArgs     = '/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /SP-'
  validExitCodes = @(0, 3010, 1641)
}

Install-ChocolateyPackage @packageArgs
