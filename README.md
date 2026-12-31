# RiftShelf

Track Solo/Duo and Flex ranks, LP changes and decay across League of Legends accounts on one Windows PC.

**[Download the patch files](https://github.com/nat1ef/RiftShelf/archive/refs/heads/main.zip)** · [Installation](#installation) · [Changelog](CHANGELOG.md) · [Report an issue](https://github.com/nat1ef/RiftShelf/issues)

![RiftShelf illustration with two fictional accounts and an LP chart](assets/preview.svg)

*Illustration with sample data. Your cards use the profile artwork returned by League.*

RiftShelf 1.2.2 is an independent community modification of [LoLHub by OrhuunA](https://github.com/OrhuunA/LoLHubReleases). This repository distributes a patch. You need a compatible local installation of LoLHub 1.0.1. The original executable, Riot artwork and personal account files are excluded.

## Installation

**Requirements** — Windows 10 or 11 x64, Windows PowerShell 5.1, the Riot Client and League of Legends. This installer is for a fresh RiftShelf installation. If you already have RiftShelf 1.2.2, keep your current installation.

1. Install the original **LoLHub 1.0.1** from [OrhuunA’s releases](https://github.com/OrhuunA/LoLHubReleases/releases). Leave it in its default location.
2. Exit LoLHub and RiftShelf from the system tray. Back up your existing profile privately before making changes.
3. Download the [RiftShelf ZIP](https://github.com/nat1ef/RiftShelf/archive/refs/heads/main.zip) and choose **Extract All**. Review the scripts before running them.
4. Open the extracted folder and double-click **Install.cmd**. The installer verifies the original files and builds the patched app locally.
5. If asked, choose whether to copy your existing LoLHub profile and enable hourly reminders. Both options default to **No**.
6. Open **RiftShelf** from the Start menu. Check that your accounts are present before removing any older installation.

The installer leaves LoLHub in place. It stops on an unsupported build or an existing RiftShelf program directory. If Windows blocks unsigned scripts, follow your device policy. Do not disable security controls.

### Verify your copy without installing

From the extracted folder, run this in Windows PowerShell.

```powershell
.\Install.ps1 -VerifyOnly
```

For a custom LoLHub location, pass its program folder to `-SourceDir`. Omit `-VerifyOnly` to install.

```powershell
.\Install.ps1 -SourceDir 'D:\Apps\LoLHub' -VerifyOnly
```

## First sync

1. Select **Add Account**. The first League login supplies your Riot ID.
2. Use **Login** and complete any Riot verification yourself. If automatic input or Play fails, finish in the Riot Client.
3. Wait for the League home screen, then select **Sync active account**. Repeat once for each profile.
4. Open an account and choose **Sync LCU** for a detailed result. **Synced** confirms all requested data. **Partial** lists missing items. **Retry** indicates a failed check or a different active account.

| Feature | What to expect |
| --- | --- |
| Account cards | League profile background, favorites, groups, notes and compact view. The last known artwork stays available after logout when cached. |
| Ranked dashboard | Separate Solo/Duo and Flex records, LP chart, observed peak, daily change and personal goals. History begins at the first successful sync. |
| Recent form | Win rate, streaks and champion KDA from up to 20 available ranked matches per queue. |
| Decay | Estimated days from the last sync for eligible accounts. Alerts at 7, 3, 2 and 1 days. Check League for the actual deadline. |
| Account penalties | Reads supported English or Greek notices during login. PERMA requires an explicit permanent notice. Missing information does not establish that an account is clear. |
| Game Tools | Role-specific ban preferences, a default and an Off option. Review current Riot rules before enabling automation. |

## Local data and privacy

RiftShelf stores account data under `%APPDATA%\RiftShelf`. Import copies selected files from `%APPDATA%\lolhub-electron`, compares SHA-256 hashes and leaves the originals untouched. Automatic backups are local. Treat the entire folder as sensitive. The application stores its local encryption key alongside account data, so anyone with access to the folder may be able to recover credentials.

Never upload account exports, keys, login details, raw logs or screenshots containing personal information to an issue. Include only your app version, Windows version, reproduction steps and a redacted error message.

Profile art and champion information may be fetched from Riot Data Dragon and CommunityDragon. Reminders use saved observations while you are signed in to Windows. They cannot see games played elsewhere until the next sync.

## Troubleshooting and removal

- **Unsupported file** — check the original version and file hashes in [runtime.json](runtime.json). Modified LoLHub installations are unsupported.
- **Missing background** — sign in to that account, open League and sync again. A selected fallback champion is used if profile artwork is unavailable.
- **No notification** — check Windows notification permissions and Do Not Disturb. An account above seven days will not trigger a reminder.
- **Remove the patch** — exit RiftShelf. If you enabled background checks, run `.\Reminders.ps1 remove` in the extracted folder. Remove the RiftShelf shortcut and `%LOCALAPPDATA%\Programs\RiftShelf`. Keep your roaming profile if you want to retain accounts.

## Build and testing

[changes.json](changes.json) contains byte ranges to copy from the original application archive and UTF-8 text additions. [Install.ps1](Install.ps1) checks the source, reconstructed archive and runtime files before installation. No remote script download is required.

| Archive | SHA-256 |
| --- | --- |
| Original LoLHub 1.0.1 | `1a10da90d594dd6d806979afe86208b3d9e5eb54f0c42247846e9d88d93a72ea` |
| RiftShelf 1.2.2 | `119d5f94ba71631fc8c0b962976a12775dd905bf24e04e20be18384991c27a41` |

Archive reconstruction and runtime hashes were checked locally. Profile migration and client responses were tested with fixtures. A fresh installation on a second PC and every live Riot Client flow have not been verified. Updates to the client can change compatibility.

## Credits

The original account manager was created by [OrhuunA](https://github.com/OrhuunA/LoLHubReleases). RiftShelf is maintained independently by [nat1ef](https://github.com/nat1ef). It is unaffiliated with OrhuunA and Riot Games. League of Legends and its assets belong to Riot Games.
