# RiftShelf

A standalone Windows desktop app for managing League of Legends profiles, ranked progress and decay reminders.

**[Download RiftShelf 2.0.0 for Windows x64](https://github.com/nat1ef/RiftShelf/releases/download/v2.0.0/RiftShelf-2.0.0-Setup.exe)** · [All releases and checksums](https://github.com/nat1ef/RiftShelf/releases)

## Getting started

1. Close any running copy of RiftShelf. Run the installer on Windows 10 or 11 x64 with .NET Framework 4.8. No LoLHub installation or Node.js runtime is required.
2. Choose whether to schedule hourly decay reminders. Windows must allow notifications.
3. On upgrade, accept the import prompt if you want to copy detected local accounts. Check your cards before removing any earlier installation. Keep your original data and key together until you verify the import.
4. For a new account, add the login name, then sign in through Riot Client. Confirm the profile on first sync. Complete any MFA prompts yourself. Check the client path in settings if launch fails.
5. Open League and sync again after playing. A saved profile is a snapshot. Inactive accounts cannot refresh themselves.

## Features

- Profile cards with backgrounds, Solo and Flex stats, LP history, goals and comparison
- Local League client sync for inventory, match history and visible account restrictions
- Estimated decay reminders for saved profiles, including an optional Windows scheduled task
- Riot Client login assistance and Play detection, plus optional ready check, champion pick and role-based bans
- Local backups and password-protected transfer files

## Privacy and limitations

Saved passwords use Windows DPAPI for the current Windows user. Keep your Windows session and backup passphrase private. Profile metadata is stored under %APPDATA%\RiftShelf\Desktop. Uninstalling leaves profile data in place. Never attach account files, keys or client logs to public issues.

RiftShelf reads local client data and checks GitHub Releases for updates. Install updates manually. Client changes, language and focus can affect automation. A missing penalty indicator does not establish account standing. Verify penalties and decay in the official client.

The installer is unsigned. Compare its SHA-256 with SHA256SUMS.txt on the release page. Review [Riot policies](https://developer.riotgames.com/docs/lol) before use. Client automation can put an account at risk. RiftShelf is independent and is not endorsed by Riot Games.

## Build

On Windows x64 with .NET Framework 4.8 and Inno Setup 6, run build.ps1 in Windows PowerShell. It compiles the app, runs fixture tests and creates the installer and checksum in out. Live login, notifications and champion select require separate manual testing.

Inspired by [LoLHub by OrhuunA](https://github.com/OrhuunA/LoLHubReleases). This version runs independently and ships no LoLHub executable.
