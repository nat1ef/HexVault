# HexVault security review · 2 January 2027

A maintainer-side source review, not independent certification. The starting point was [v1.0.22](https://github.com/nat1ef/HexVault/tree/v1.0.22). The [initial CodeQL run](https://github.com/nat1ef/HexVault/actions/runs/53225954058) covered 17 of 17 C# files and reported zero findings. Check [current results](https://github.com/nat1ef/HexVault/actions/workflows/codeql.yml) separately.

| Reviewed path | Observation |
| --- | --- |
| [Saved passwords](src/Data.cs) | DPAPI CurrentUser protects the password field. The username and profile metadata remain readable. Windows account access matters. |
| [Riot login](src/Riot.cs) | UI Automation selects a process by expected path and checks foreground focus and the password field. It trusts local executables and configured paths. The review found no code sending Riot passwords to a developer endpoint. |
| [Backups](src/Data.cs) | Older imports could protect an empty password, making manual profiles appear to have a saved password. Version 1.0.23 fixes new imports. For previously imported cards, select Remove saved password and save. [Tests](src/Tests.cs) cover both cases using fixtures. |
| [External requests](PRIVACY.md) | Reviewed network calls, browser links, local loopback certificate handling and clipboard behavior. No live packet capture or test with real passwords was performed. |
| [Distribution](.github/workflows/release.yml) | Added provenance verification before publishing and disabled retained checkout credentials. The app still verifies a same-release checksum. Windows code signing and independent review remain outstanding. |

Automated tests use synthetic accounts. They do not establish Riot approval, verify future releases, assess every third-party dependency or guarantee protection against other programs running under your Windows account.
