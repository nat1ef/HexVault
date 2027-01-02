# Verify HexVault

Use the [latest stable release](https://github.com/nat1ef/HexVault/releases/latest). For manual login, leave Password blank when adding the account. Read [what the application stores and sends](PRIVACY.md).

## Check a download before opening it

From 1.0.23, the [release workflow](.github/workflows/release.yml) generates GitHub provenance attestations for Setup and the application. Older builds do not have these proofs. Use a recent [GitHub CLI](https://cli.github.com/) with GitHub access. In PowerShell, from the folder containing Setup, run:

```powershell
$file = ".\HexVault-1.0.24-Setup.exe"
Get-FileHash $file -Algorithm SHA256
gh attestation verify $file --repo nat1ef/HexVault --signer-workflow nat1ef/HexVault/.github/workflows/release.yml --source-ref refs/heads/main
```

Compare the hash against SHA256SUMS.txt. Compare the verified source commit against the release's source link. For a strict comparison add `--source-digest` followed by that full commit SHA. To check the installed application, substitute the actual path to HexVault.exe in the verification command. Stop if checks fail or the build source differs.

- The installer has no Windows Authenticode signature. GitHub provenance identifies the workflow and source that produced the file. It cannot certify code safety or protect against every compromise.
- The [in-app updater](src/Updates.cs) compares the installer to the manifest on the same release. It does not independently verify attestations. To verify first, decline the update prompt and download manually.
- [CodeQL](https://github.com/nat1ef/HexVault/actions/workflows/codeql.yml) analyzes C# on pushes, pull requests and a weekly schedule. Green means the workflow completed. Inspect the summary for reported findings. This does not cover every runtime behavior, installer script or third-party service.
- VirusTotal links look up a public installer hash. Missing reports and zero detections are not safety guarantees. Never upload personal files for scanning.

## Review and report

Inspect [storage](src/Data.cs), [sign-in](src/Riot.cs), [client requests](src/League.cs), [network destinations](PRIVACY.md), [build](build.ps1) and [Setup](setup.iss). See the [maintainer review](SECURITY-REVIEW.md) for scope and limitations.

Report concerns privately to **nat1ef** on Discord. Include the version and redacted steps using test data. Never post credentials, lockfiles, backups or private account details in an issue. The latest stable release is the supported version.
