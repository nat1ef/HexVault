# RiftShelf 1.0

A Windows account manager with profile backgrounds, Solo and Flex history, local client sync, decay reminders and role preferences. Based on [LoLHub by OrhuunA](https://github.com/OrhuunA/LoLHubReleases).

**[Get the 1.0 build kit](https://github.com/nat1ef/RiftShelf/releases/tag/v1.0)**

The public release contains a local builder. The finished installer runs offline without a separate LoLHub installation. The kit does not redistribute the upstream application. Use your own compatible copy to build for personal use.

## Build once

1. On a Windows x64 build PC with LoLHub 1.0.1, .NET Framework 4.8 and Inno Setup 6, extract the release ZIP into an empty folder.
2. Review the scripts. In Windows PowerShell run `.\Build.ps1` from that folder. For a custom path add `-SourceDir "D:\Apps\LoLHub"`. The builder verifies the source files and creates a separate bundle.
3. Find **RiftShelf-1.0-Setup.exe** in the out folder. The installer and builder are unsigned. Respect your device's script policy.

## Install

Close RiftShelf from the tray, run Setup and choose your shortcuts and reminders. Version 1.0 upgrades Classic in place. Existing Classic profiles stay in %APPDATA%\RiftShelf\Classic. On first use, matching legacy data can be copied if present. Keep the original account file and key until you verify your cards. Standalone Desktop profiles use a different credential format.

## Using RiftShelf

- Click **Add Account** and enter your Riot login username. Sign in and verify the Riot ID before syncing.
- Search for accounts or use **Sort & Filter**. Use **Edit List** to change a card.
- Open a profile and select **Sync LCU** for ranks, champions and skins. Inactive profiles display saved data. Decay dates are estimates.
- Game Automation supports separate Top, Jungle, Mid, Bot and Support bans. Leave automation disabled unless you have checked Riot's rules.

## Vanguard and privacy

No Riot approval or protection from penalties is guaranteed. Auto Accept, Auto Pick and Auto Ban perform client actions for you. Review [Riot's third-party app policy](https://support.riotgames.com/en-us/riot/events/third-party-applications). Keep your account files, local key and backups private.

The current builder is under **kit/**. Earlier source remains for reference. The classic interface uses Electron and the local packaging helper uses C#.
