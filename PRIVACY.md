# HexVault privacy guide

Applies to version 1.0.23. This is a description of the implementation, not an independent audit.

## Sign in without saving a password

Add your login name and leave Password blank. Enter your password only in Riot Client. For an existing profile, edit it, select **Remove saved password** and save. Leaving an existing password field blank keeps its previous value.

## What stays on the PC

Open **Settings → Open data folder**. Depending on installation history, the Desktop folder lives under HexVault or RiftShelf in Windows Roaming AppData. Windows or third-party backup software may copy these files.

- [Storage](src/Data.cs) writes profiles.json, settings, usernames, public Riot IDs, server, notes, match and collection data. These fields are readable. The optional saved password is protected separately using Windows DPAPI for the current user. Other programs running as that user may also decrypt it.
- [Auto-login](src/Riot.cs) decrypts the saved password in memory and enters it in a Riot Client password field via Windows UI Automation. Riot Client performs authentication. The current source has no HexVault account service or developer password collection endpoint.
- [View and Copy](src/Dialogs.cs) can reveal saved passwords to anyone using your unlocked Windows session. Copy exposes text to clipboard readers. The app attempts to clear an unchanged clipboard after 20 seconds. History and cloud sync can retain copies.
- [Backup and migration](src/Data.cs) can read passwords in memory. Exported .rift files include saved credentials encrypted under the export passphrase. Use a strong unique passphrase. Automatic local backups can retain previous DPAPI entries. Import does not erase original files.
- Artwork, splash choices, League configuration backups and optional scheduled reminders use local storage. Reminders can display account information on the desktop.

## Connections

| Destination | Trigger and information |
| --- | --- |
| [Local League Client](src/League.cs) | Sync and optional client actions use HTTPS on 127.0.0.1 with the local client lockfile token. This request accepts the local certificate, disables redirects and bypasses proxies. It relies on the local client and lockfile being trustworthy. |
| [GitHub](src/Updates.cs) | When enabled at startup or requested manually, check the latest release. Download the installer and checksum after approval. Requests include the app version. GitHub may redirect downloads to its asset hosts. |
| [OP.GG](src/Dpm.cs) | Sync Ranks sends public Riot IDs and regions after confirmation. Multi OP.GG opens filtered IDs grouped by region in your browser. The URL can reveal that these IDs were looked up together. |
| [DPM.LOL](src/Dashboard.cs) | The profile button opens the public Riot ID in the browser. |
| [Riot Data Dragon](src/League.cs) | Game versions, champion metadata and [fallback art](src/Dialogs.cs) use ddragon.leagueoflegends.com. |
| [CommunityDragon](src/Splash.cs) | Gallery and profile images can request catalog, champion and skin paths from raw.communitydragon.org and [cdn.communitydragon.org](src/Views.cs). |
| GitHub documentation | Settings links open public pages in your browser. |

External services can see connection metadata such as IP addresses. Browser visits can use existing cookies and history. No Riot password is needed for public lookups. VirusTotal links in release notes use the installer hash. The desktop app does not upload profiles to VirusTotal.

## Remove data

Removing a card updates the active list. Previous files can remain. To erase local copies, locate the folder first, exit from the tray and review profile files, Backups, exports and previous installations. Uninstalling alone can leave these files. Never send these files, lockfiles, client logs or credentials to support.
