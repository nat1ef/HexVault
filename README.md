# HexVault



Developed by [nat1ef](https://github.com/nat1ef) · **Discord** `nat1ef` · [Support & Bug Reports](#support--bug-reports)

[![CodeQL](https://github.com/nat1ef/HexVault/actions/workflows/codeql.yml/badge.svg)](https://github.com/nat1ef/HexVault/actions/workflows/codeql.yml)
[![Build and verification](https://github.com/nat1ef/HexVault/actions/workflows/release.yml/badge.svg)](https://github.com/nat1ef/HexVault/actions/workflows/release.yml)
[![Build provenance](https://img.shields.io/badge/Verify-build%20provenance-196F6A)](SECURITY.md)

**HexVault is a Windows account manager for League of Legends.** Switch between Riot accounts, compare Solo/Duo and Flex ranks, and see which accounts may lose LP to inactivity.

- **Switch accounts** from a profile card or the tray menu. Sign out in League, then let HexVault sign in to the selected account or enter your credentials yourself.
- Choose **All servers** or a specific server beside Search. **Multi OP.GG** opens the filtered profiles in your browser, grouped by server in sets of up to five. Only public Riot IDs and regions are included.
- **Sync Ranks** checks all saved profiles with missing Solo or Flex ranks. Use the pencil to set a public Riot ID (Name#Tag) and server if needed. Confirm once to send those IDs and regions to OP.GG. No account login is needed. Ranks, LP, wins, losses, games and win rate reflect the latest available public snapshot and can be delayed. Unavailable entries stay unchanged. League data takes priority, including Unranked.
- **DPM.LOL** opens the selected public profile in your browser.
- **Track ranked progress** with LP history, win rates, season goals and estimated decay reminders.
- **Browse your collection** across profiles. Sync the active account to refresh champions, skins, Blue Essence and RP.
- **Set up optional game actions** including Auto Accept, Auto Pick and a different ban for each role.

## Security & privacy

**You can use HexVault without saving a Riot password.** Leave Password blank when adding a profile and sign in directly in Riot Client. Auto-login uses [Windows DPAPI](src/Data.cs) and [Windows UI Automation](src/Riot.cs). Other software running as your Windows user may decrypt saved passwords.

The installer is unsigned by Windows Authenticode. Starting with 1.0.23, you can verify the build on GitHub before running it.

[Verify the installer](SECURITY.md) · [Data and network destinations](PRIVACY.md) · [Source review and limitations](SECURITY-REVIEW.md) · [Release workflow](.github/workflows/release.yml)

**[Download HexVault for Windows x64](https://github.com/nat1ef/HexVault/releases/latest)** · [Release notes and SHA-256](https://github.com/nat1ef/HexVault/releases/latest)

Use the pencil to edit a profile. Solo and Flex each show a decay estimate when available. **Last sync** shows the local time of the latest sync, including partial results.

![HexVault showing Solo and Flex ranks, LP, win rates and decay estimates for three fictional profiles](docs/profiles.png)

Use the left sidebar for **Accounts**, **Dashboard**, **Game Automation** and **Settings**. Press **Esc** to close the current panel and return to the previous view.

*Screenshots use fictional profiles. Each card displays the synced profile background when available, with a rank-colored landscape as the fallback.*

## Install in one step

Run the **HexVault Setup** executable from the latest release on Windows 10 or 11 x64 with .NET Framework 4.8. The installer is unsigned and works offline. You do not need LoLHub, a separate patch or any build tools. Riot Client, League of Legends and a connection are required for live sync.

Close previous versions from the tray first. Existing native profiles are loaded automatically. On a fresh installation, accept the optional import prompt if you want to copy detected local profiles. Keep your backups until you have checked all accounts.

## 1. Add a profile

Choose **+ Add Account** and enter your Riot login username. HexVault detects your Riot ID and server after you sign in.

- **Automatic login** requires your Riot password. HexVault stores it locally using Windows encryption (DPAPI).
- **Manual login** lets you leave the password blank and sign in through the Riot Client yourself.

Select **Save account**. Use **Edit List → Edit → More options** for groups, notes and fallback artwork. **View** reveals the password for up to 10 seconds. **Copy** puts it on the clipboard, which HexVault tries to clear after 20 seconds if unchanged. Clipboard history and other apps may retain copies.

![Add Account dialog showing the username and password controls](docs/add-account.png)

## 2. Sign in and sync

**Sign in.** Click **LOGIN** on the card. Complete any verification in Riot Client. HexVault looks for Play on the League product page and retries up to twice if the client does not start. If already signed in to Riot, use **Play League** in HexVault to retry without signing out. Verify the detected Riot ID on first sync. League supplies your server during sync.

**Switch accounts.** Click **LOGIN** on another card while idle or in a lobby. Choose **Sign Out** yourself in League (open × if needed). HexVault waits up to three minutes for League to close, then looks for the Riot sign-in form. Use **Cancel switch** on the target card to stop waiting.

- After a verified login, watch for **Login successful**, then **Syncing data** and finally **Synced** or a specific warning. If minimized, check Windows notifications.
- **LIVE** marks the detected profile. Click **Sync Data** to refresh Solo/Duo and Flex ranks, LP, match history, balances and collections for the active account. Both sync buttons turn green and show **Synced** when the refresh succeeds. **Idle** means League is connected outside a game. **Offline** means HexVault has no active League profile.
- Click the card to browse **Champions**, **Skins**, **Solo / Duo** or **Flex**.
- Use **Sort & Filter** for queue, group, favorites and compact view. Switching **Compact** returns to the first row. **Edit List** shows management controls.

![Compact account cards and League connection status](docs/compact.png)

Connection status appears in the sidebar. Temporary notices appear at the lower right. **Partial sync** lists the parts that could not be refreshed. Previously saved balances and collections may still appear. Wait for the League home screen and retry **Sync Data** on the live profile.
- Decay dates are estimates from the last sync. Select hourly reminders during setup for checks while HexVault is closed.

### Browse your collection

Select **Champions** or **Skins**, search by name and select a tile for a larger illustration. The counters exclude duplicate client variants and base skins. Use **Back** or **Esc** to return without opening another window.

![Champion collection with searchable portrait tiles](docs/champions.png)

![Skin collection with artwork and names](docs/skins.png)

Select a thumbnail for a larger view. **Back** returns to the same collection page.

![Champion preview with a dedicated Back button](docs/artwork.png)

### Track Solo and Flex

Select **Solo / Duo** or **Flex** for LP history, recent results and champion performance. Select **Set goal** or **Edit goal** to choose a target for that queue. The LP chart appears after two recorded observations.

![Rank, LP history, season goal and champion results](docs/ranked.png)

## 3. Compare progress

Choose **Dashboard** in the left sidebar and switch between Solo / Duo and Flex. The summary shows games, wins, losses and win rate across profiles. **Today** compares the current LP with the last observation before midnight or the first observation today. **Observed peak** covers saved history only. Click a row to open the profile. Use **Next** and **Previous** to browse more than five profiles.

![Dashboard comparing ranked profiles](docs/dashboard.png)

## 4. Configure role preferences

Open **Game Automation**. In the example, Top uses Jax, Bot uses Twitch and Jungle is set to Off. Mid and Support inherit Yasuo from the default field. The switches are off. Review Riot rules before using automated actions.

![Game Automation with separate Auto Accept, Auto Pick and Auto Ban panels](docs/game-tools.png)

## Settings

Check client paths, backup options and notification delivery without leaving the main window.

**Minimize to tray** is enabled by default. **Start in tray with Windows** is optional. Save Settings to apply it to your Windows user. Right-click the tray icon to switch accounts, toggle Auto Accept, Auto Pick or Auto Ban, or configure roles. Double-click the tray icon to open the window. **Close to tray** controls what happens when you close the window.

### Update HexVault

**Check for updates at launch** compares the latest GitHub release with your version and asks before downloading the installer.

On approval, HexVault verifies the file against SHA256SUMS.txt from the same release, closes and opens Setup. Complete Setup to finish updating. The checksum detects corruption, but the installer is unsigned. When hidden in the tray, use **Settings → Check updates** to start the update.

### Account background

Open **Settings → Choose splash art**. Search for a champion, select a skin and choose Bright, Balanced or Dark. **Apply background** saves a local copy. **Reset** restores the plain background. The splash extends behind the header and scrollbar. Account cards keep their own League artwork. The gallery reads the League catalog or uses CommunityDragon when League is offline. The first lookup needs the client or an internet connection.

![Champion search and splash preview](docs/gallery.png)

![Accounts with a custom background](docs/background.png)

![Settings and data management](docs/settings.png)

Open **Settings → Security & Privacy** to review your options.

![Security and privacy settings](docs/privacy.png)

## Support & Bug Reports

For questions or bug reports, message **`nat1ef`** on Discord.

When reporting a bug, include your HexVault version, what you did and what happened. Hide personal details in screenshots and never share passwords or account backups.

## Troubleshooting

| Symptom | What to check |
| --- | --- |
| Riot Client does not launch | Verify the RiotClientServices.exe and LeagueClient.exe paths in Settings. |
| Rank or artwork is stale | Wait for the League home screen and sync the matching card again. |
| No alerts | Check Windows notifications, Task Scheduler and the last sync time. |
| A profile is missing | Keep the original account file and key together. Existing native accounts prevent automatic merging. |

## Privacy and Vanguard

HexVault uses Windows DPAPI for saved passwords. Use **Settings → Open data folder** to locate your profile data. Updates keep the existing folder. Never share your profile folder, backup passphrase or client logs. The app checks GitHub Releases for updates and can fetch artwork from Riot services.

The C# app uses the local League client interface and Windows UI Automation. It does not install a driver, inject game code or disable Vanguard. This does not guarantee account safety. Auto Accept, Auto Pick and Auto Ban act on your behalf. We recommend keeping these actions disabled and reviewing [Riot’s policy](https://support.riotgames.com/en-us/riot/events/third-party-applications). HexVault is not endorsed by Riot Games.

## Build and verification

Windows Forms · C# · .NET Framework 4.8 · Inno Setup 6

Run `build.ps1` in Windows PowerShell to compile, run the 65 checks and create the unsigned installer in `out`. Release automation also checks installation on a clean Windows runner and verifies the downloaded executable. These tests do not exercise live Riot sign-in, Play, champion select or notification delivery.

## License

The [MIT License](LICENSE) covers HexVault's original code, build scripts and documentation. It does not license third-party content, including Riot Games rank emblems bundled with Setup, champion and skin artwork, images in screenshots or trademarks. These remain subject to their owners' terms. See [Riot's fan content policy](https://www.riotgames.com/en/legal).

## Code signing policy

**Windows Authenticode signing is not active.** No certificate has been issued to this project by SignPath Foundation. GitHub build attestations let you [verify the origin of Setup and HexVault.exe](SECURITY.md). They do not provide a Windows publisher signature.

[**nat1ef**](https://github.com/nat1ef) maintains the project, reviews outside contributions and is responsible for release approval. If signing is enabled, only builds from the [public release workflow](.github/workflows/release.yml) reviewed and approved by the maintainer will be eligible. Third-party binaries are excluded from signing. See the [privacy policy](PRIVACY.md) for network services and data handling.

## Credits

League of Legends rank emblems and champion artwork belong to Riot Games. Emblems are supplied through [CommunityDragon](https://raw.communitydragon.org/latest/plugins/rcp-fe-lol-static-assets/global/default/images/ranked-emblem/) and included in the installer. Collection images use local client assets or the CommunityDragon CDN and are cached locally.

Thanks to **[OrhuunA](https://github.com/OrhuunA/LoLHubReleases)**, creator of LoLHub, for the account-card layout and workflow inspiration. HexVault uses its own native Windows implementation. No LoLHub binaries are bundled or downloaded.
