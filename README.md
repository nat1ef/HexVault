# HexVault 1.0.11

Manage League of Legends profiles on Windows, compare Solo and Flex progress, and track estimated decay dates.

**[Download HexVault for Windows x64](https://github.com/nat1ef/RiftShelf/releases/download/v1.0.11/HexVault-1.0.11-Setup.exe)** · [Release notes and SHA-256](https://github.com/nat1ef/RiftShelf/releases/latest)

![HexVault showing Solo ranks, LP, win rates and decay estimates for three fictional profiles](docs/profiles.png)

Use the left sidebar for **Accounts**, **Dashboard**, **Game Automation** and **Settings**. Press **Esc** to close the current panel and return to the previous view.

*Screenshots use fictional profiles. Each card displays the synced profile background when available, with a rank-colored landscape as the fallback.*

## Install in one step

Run **HexVault-1.0.11-Setup.exe** on Windows 10 or 11 x64 with .NET Framework 4.8. The installer is unsigned and works offline. You do not need LoLHub, a separate patch or any build tools. Riot Client, League of Legends and a connection are required for live sync.

Close previous versions from the tray first. Existing native profiles are loaded automatically. On a fresh installation, accept the optional import prompt if you want to copy detected local profiles. Keep your backups until you have checked all accounts.

## 1. Add a profile

Choose **+ Add Account**, enter your Riot login username and server, then save. Leave the password blank for manual sign-in. The small form stays over your profile cards. Use **Edit List → Edit → More options** for groups, notes and fallback artwork. **View** reveals the password for up to 10 seconds. **Copy** puts it on the clipboard, which HexVault tries to clear after 20 seconds if unchanged. Clipboard history and other apps may retain copies.

![Add Account dialog showing the username, password controls and server](docs/add-account.png)

## 2. Sign in and sync

Click **LOGIN** on the card. Complete any verification in Riot Client. If League does not launch, press **Play** there. Verify the detected Riot ID on first sync. Sign out of an existing League session before switching accounts.

- **LIVE** marks the detected profile. Click **Sync LCU** to refresh that card.
- Click the card to browse **Champions**, **Skins**, **Solo / Duo** or **Flex**.
- Use **Sort & Filter** for queue, group, favorites and compact view. **Edit List** shows management controls.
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

![Settings and data management](docs/settings.png)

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

Run `build.ps1` in Windows PowerShell to compile, run the 35 checks and create the unsigned installer in `out`. Release automation also checks installation on a clean Windows runner and verifies the downloaded executable. These tests do not exercise live Riot sign-in, Play, champion select or notification delivery.

## Credits

League of Legends rank emblems and champion artwork belong to Riot Games. Emblems are supplied through [CommunityDragon](https://raw.communitydragon.org/latest/plugins/rcp-fe-lol-static-assets/global/default/images/ranked-emblem/) and included in the installer. Collection images use local client assets or the CommunityDragon CDN and are cached locally.

Thanks to **[OrhuunA](https://github.com/OrhuunA/LoLHubReleases)**, creator of LoLHub, for the account-card layout and workflow inspiration. HexVault uses its own native Windows implementation. No LoLHub binaries are bundled or downloaded.




