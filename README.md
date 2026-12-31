# <img src="docs/icon.png" width="46" align="absmiddle" alt=""> RiftShelf

## Classic 4.0.0

**[Download the Windows Classic patch](https://github.com/nat1ef/RiftShelf/releases/download/v4.0.0/RiftShelf-Classic-4.0.0-Setup.exe)** · [Release notes and checksum](https://github.com/nat1ef/RiftShelf/releases/tag/v4.0.0)

**Classic requires a local LoLHub 1.0.1 installation.** For a standalone app use [RiftShelf 3.0.0](https://github.com/nat1ef/RiftShelf/releases/tag/v3.0.0).

Classic preserves the earlier LoLHub layout with RiftShelf profile backgrounds, ranked sync, decay tracking and role-based bans. This update adds subtle hover, selection and keyboard focus styling. Credit to [OrhuunA](https://github.com/OrhuunA/LoLHubReleases) for LoLHub.

Close both apps, run the unsigned Windows x64 setup and select the folder containing LoLHub.exe. Setup verifies and patches local files in a separate program directory. Keep your original installation and profile backups. On first launch Classic imports matching profiles using the earlier encrypted login data. Existing Classic profiles stay in place. Check your accounts before removing anything.

Hourly reminders are optional. Windows script policy may prevent reminder registration. Review Riot policies before using client automation. No guarantee against penalties.

Classic data lives in %APPDATA%\RiftShelf\Classic. Classic and standalone profiles do not sync with each other after import. Use one reminder schedule to avoid duplicate alerts. The installer uses a C# patch helper and the existing Electron runtime. The screenshots and build instructions below describe the standalone edition.

## Standalone 3.0.0

A standalone Windows desktop app for managing League of Legends profiles, ranked progress and decay reminders.

**[Download RiftShelf 3.0.0 for Windows x64](https://github.com/nat1ef/RiftShelf/releases/download/v3.0.0/RiftShelf-3.0.0-Setup.exe)** · [All releases and checksums](https://github.com/nat1ef/RiftShelf/releases)

![RiftShelf 3.0 classic profile cards with demo accounts](docs/profiles.png)

*Illustrated walkthrough with fictional data. Expand the illustrated sections below to see the Windows interface.*

## Vanguard and account safety

**RiftShelf has no verified Riot approval or guarantee against account penalties.** Vanguard running alongside a program does not establish that Riot permits its features.

- **Profile tracking** reads rank, match history and inventory through the local League client interface. The Windows app does not install a driver, inject code into League, read game process memory or disable Vanguard.
- **Login and Play** use Windows UI Automation to interact with Riot Client. Leave the password blank and sign in manually if you prefer to handle your credentials yourself.
- **Auto Accept, Auto Pick and Auto Ban** send actions to the League client on your behalf. Riot flags automated actions as a concern. We recommend leaving all three unchecked under **Game tools** and confirming your own ready checks, picks and bans. This does not guarantee approval of other features.

Review [Riot’s third-party application policy](https://support.riotgames.com/en-us/riot/events/third-party-applications) and [League developer policies](https://developer.riotgames.com/docs/lol). Inspect the [client integration](src/League.cs) and [sign-in code](src/Riot.cs) before deciding whether to use the app.

## Install or upgrade

Close RiftShelf, download the **Setup.exe** above and run it on Windows 10 or 11 x64 with .NET Framework 4.8. No LoLHub installation is required. Select hourly reminders during setup if you want decay alerts while the app is closed.

**Upgrading?** If the import prompt appears, choose **Yes**. Check your profile count and test sign-in before removing the old app. Keep the old account file and its key together.

## 1. Add your first account

Click **+ Add account**. Enter your Riot login username and server. Leave the password blank for manual sign-in. Choose a group if you want to filter your cards later, then click **Save account**.

![The new account form with optional password, region, group and notes](docs/add-account.svg)

<details>
<summary>View original Windows screenshot</summary>

![The new account form with optional password, region, group and notes](docs/add-account.png)

</details>

## 2. Sign in and sync

![Login, Play and Sync LCU in order](docs/sync.svg)

Click **Login** on the card. Complete any Riot verification yourself. If League does not launch automatically, click **Play** in Riot Client. Confirm the detected Riot ID on first sync. If the wrong account is open, sign out before switching.

In the Windows app, **LIVE** marks the active profile. Click **Sync LCU** to refresh it from the League client. **Stats** opens rank history and inventory. Use **Edit** to change a group or note.

## 3. Compare ranks

Open **Dashboard** and switch between Solo / Duo and Flex. **Today** shows the LP change since the last recorded rank before midnight or the first sync today. **Peak observed** only covers recorded snapshots. Select a row and click **View profile** for details.

![Dashboard comparing three profiles in Solo and Duo](docs/dashboard.svg)

<details>
<summary>View original Windows screenshot</summary>

![Dashboard comparing three profiles in Solo and Duo](docs/dashboard.png)

</details>

## 4. Set different bans by role

Open **Game tools**. In this example, Top uses Jax, Bot uses Twitch and Jungle skips the ban. Mid and Support inherit Yasuo from **Default ban**. The **Auto ban** checkbox is off in this example. Review Riot rules before enabling any automation. Click **Save game tools** to keep your choices.

![Champion select settings with different bans for Top and Bot](docs/game-tools.svg)

<details>
<summary>View original Windows screenshot</summary>

![Champion select settings with different bans for Top and Bot](docs/game-tools.png)

</details>

## Troubleshooting

| Symptom | What to check |
| --- | --- |
| Riot Client does not open | In Settings, check the paths to RiotClientServices.exe and LeagueClient.exe. |
| A rank looks stale | Sign into that profile, wait for the League home screen and click Sync LCU. Inactive cards show saved data. |
| No decay alert | Sync the account, check Windows notification permissions and verify that hourly reminders were selected during setup. |

## Privacy and limitations

Saved passwords use Windows DPAPI for the current Windows user. Keep your Windows session and backup passphrase private. Profile metadata is stored under %APPDATA%\RiftShelf\Desktop. Uninstalling leaves profile data in place. Never attach account files, keys or client logs to public issues.

RiftShelf reads local client data and checks GitHub Releases for updates. Install updates manually. Client changes, language and focus can affect automation. A missing penalty indicator does not establish account standing. Verify penalties and decay in the official client.

The installer is unsigned. Compare its SHA-256 with SHA256SUMS.txt on the release page. Review [Riot policies](https://developer.riotgames.com/docs/lol) before use. Client automation can put an account at risk. RiftShelf is independent and is not endorsed by Riot Games.

## Build

RiftShelf is written in C# with Windows Forms on .NET Framework 4.8. PowerShell handles the build and scheduled reminder setup. Inno Setup packages the Windows installer.

On Windows x64 with .NET Framework 4.8 and Inno Setup 6, run build.ps1 in Windows PowerShell. It compiles the app, runs fixture tests and creates the installer and checksum in out. Live login, notifications and champion select require separate manual testing.

Inspired by [LoLHub by OrhuunA](https://github.com/OrhuunA/LoLHubReleases). This version runs independently and ships no LoLHub executable.

