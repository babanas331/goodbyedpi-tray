# GoodbyeDPI Tray: a tray launcher + privacy-focused setup

**English** | [Türkçe](README.tr.md)

<p align="center"><img src="docs/dns-flow.png" width="760"></p>

## Why use it?

- 🕵️ **Stop handing your browsing list to a third-party DNS.** The popular `dnsredir` scripts send every DNS query to Yandex. This setup keeps GoodbyeDPI and uses encrypted Quad9 DNS instead.
- 🪟 **No console window.** GoodbyeDPI runs hidden, controlled from a tray icon.
- 🚀 **Starts with Windows, with no UAC pop-up every time.**
- ✅ **Nothing to trust blindly.** About 150 lines of readable C#, and no modified binaries: you use the official GoodbyeDPI release.

An add-on for [GoodbyeDPI](https://github.com/ValdikSS/GoodbyeDPI) (by ValdikSS) on Windows. It does **not** change GoodbyeDPI itself. It adds:

1. **A tray launcher** (`GoodbyeDPITepsi.cs`): starts `goodbyedpi.exe -9` hidden, with no console window. A green or grey "D" icon in the tray shows the state, and the right-click menu has Stop / Start / Quit. Only one copy can run (named mutex). It finds the right `x86` or `x86_64` binary automatically.
2. **No DNS redirection to a third party.** Many ready-made `.cmd` files use the `dnsredir` variants, which send your DNS queries to Yandex (77.88.8.8). This setup uses plain `-9` instead (`TR_quad9_baslat.cmd`).
3. **Encrypted DNS through Windows** instead: set the adapter DNS to **Quad9** (9.9.9.9, 149.112.112.112, 2620:fe::fe, 2620:fe::9) and turn on Windows' own DNS-over-HTTPS (encrypted only, no plain fallback). DNS is then both encrypted and not redirected.
4. **Autostart without UAC prompts**: a scheduled task ("at logon, highest privileges") starts the tray app. A desktop shortcut can run the task (`schtasks /run /tn "GoodbyeDPI Tepsi"`), so no admin prompt appears.

## How it differs from the stock release

| | Stock `.cmd` files | This setup |
|---|---|---|
| Window | console window stays open | hidden, tray icon only |
| DNS | `dnsredir` variants send DNS to Yandex | no redirection; Quad9 DoH through Windows |
| Start / stop | run or close a `.cmd` | tray menu, autostart at logon |

## Install

1. Download the **official** GoodbyeDPI release from the upstream repo and check it against the published hashes.
2. Build the launcher:
   ```powershell
   C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /win32manifest:app.manifest /out:GoodbyeDPITepsi.exe GoodbyeDPITepsi.cs
   ```
3. Put `GoodbyeDPITepsi.exe` in a `tepsi` folder inside the GoodbyeDPI folder, next to `x86` and `x86_64`.
4. Optional: in Windows Settings → Network → DNS, enter the Quad9 addresses above and choose "Encrypted only (DNS over HTTPS)".
5. Optional: create a scheduled task that runs the exe at logon with highest privileges.

This repo does not redistribute GoodbyeDPI or the WinDivert driver binaries. Always get them from the upstream release.

## License

The launcher and scripts are MIT, see [LICENSE](LICENSE). GoodbyeDPI is Apache-2.0, and WinDivert is LGPL-3.0 / GPL-2.0. Both belong to their authors.
