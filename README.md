<div align="center">

<img src="icons/cleangeek.png" alt="CleanGeek logo" width="96" height="96">

# CleanGeek

**Get your disk space back. Without a registry cleaner, and without being sold to.**

[![Build](https://github.com/techygeekshome/CleanGeek/actions/workflows/build.yml/badge.svg)](https://github.com/techygeekshome/CleanGeek/actions/workflows/build.yml)
[![Version](https://img.shields.io/github/v/release/techygeekshome/CleanGeek?label=version&color=4c9bff)](https://github.com/techygeekshome/CleanGeek/releases)
[![Platform](https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-0078d4)](#getting-it-running)
[![License](https://img.shields.io/badge/License-GPL--3.0-blue)](LICENSE)
[![Made by TechyGeeksHome](https://img.shields.io/badge/made%20by-TechyGeeksHome-b191f2)](https://techygeekshome.info/?utm_source=github&utm_medium=referral&utm_campaign=cleangeek)
[![Support on Ko-fi](https://img.shields.io/badge/support-Ko--fi-ff5e5b)](https://ko-fi.com/techygeekshome)

[Download](#download--run) · [What it does](#what-it-does) · [Screenshots](#screenshots) · [What it refuses to do](#what-it-refuses-to-do) · [Build from source](#build-from-source) · [Licence](#licence)

</div>

---

## 🎬 See it in action

[![CleanGeek demo video](https://img.youtube.com/vi/Z2s2p3nkIvY/maxresdefault.jpg)](https://www.youtube.com/watch?v=Z2s2p3nkIvY)

What it finds and what it will not touch, in under a minute.

---

There are gigabytes on a typical Windows machine that nothing needs: Windows Update leftovers,
the delivery-optimisation cache, crash dumps, thumbnail and icon caches, per-browser caches, and
the memory dump from a blue screen nobody is going to analyse. CleanGeek finds them, tells you
exactly how much each one is worth, and removes only what you tick.

The scan and the clean are always two separate steps. You see the number before anything is
deleted, and the recovered total afterwards.

## What it refuses to do

This is the other category with a deservedly poor reputation, so again, plainly:

- **There is no registry cleaner, and there will not be one.** It is the headline feature of
  every product in this space and it does not work. Nothing measurable gets faster, nothing gets
  more stable, and the failure mode is a machine that will not start. The upside is zero. We are
  not shipping it for the sake of a bullet point.
- **Saved passwords are not a cleanup target.** Not off by default — not present at all.
- **Cookies, history and saved form data are off by default**, and each one says in plain words
  what clearing it will cost you before you tick it.
- **Nothing is deleted outside a known, named list.** No wildcard sweeps of your profile.
- **The Recycle Bin is only emptied when you explicitly tick it**, never as part of "clean
  everything".
- **The component store (WinSxS) is not a folder it deletes from.** It is serviced, not swept.
  If it has genuinely grown too large the supported tool is
  `DISM /Online /Cleanup-Image /StartComponentCleanup`, and that is a decision to make
  deliberately rather than as part of a sweep.
- **The Prefetch folder is left alone.** Emptying it makes the next few starts slower, not faster.
- **No telemetry, no account, no bundled offers, no paid tier.**

## What it does

- 🧹 **Cleans what is actually safe to clean** — temporary files, Windows Update and delivery
  optimisation leftovers, crash dumps, thumbnail and icon caches, browser caches, the system
  memory dump, previous Windows installations.
- 🔢 **Shows the number first** — every item reports what it would recover before anything is
  removed, and the headline never counts something you have not ticked.
- ✅ **Nothing ticked by default except caches and temporary files.** Everything with a cost is
  opt-in, and says in plain words what that cost is.
- 📦 **Lists everything installed**, and hands an uninstall to the publisher's own uninstaller.
- 🚀 **Shows what starts with Windows**, and which entries you should leave alone.
- ⏰ **Scheduled scan** — it measures on a schedule and writes the result to the log. It never
  deletes on a schedule; there is no command line that can.
- ℹ️ **About and Check for updates** — the same two buttons every TechyGeeksHome tool has, at the
  foot of the sidebar. The update check runs only when you press it.
- 📖 **Guides** — five of our articles on freeing up space. The list is built in, and a page only
  opens in your browser when you click it.
- 🔒 **Skips anything in use** — nothing is removed from under a running process.

### Where 1.0 stops

Shipping the reading half first is deliberate, and it is the same order DriverGeek took: it is
most of the value with none of the risk, and the half that changes things then lands on a
codebase people have already been running.

| | 1.0 | Coming |
|---|---|---|
| Cleaning the items on the Clean screen | ✅ | |
| Emptying the Recycle Bin, when you tick it on its own | ✅ | |
| Listing installed applications, and uninstalling one | ✅ | |
| Listing what starts with Windows | ✅ | |
| Switching a startup entry off | | 1.1 |
| Sign-in scheduled tasks in the startup list | | 1.1 |
| Store apps on the Installed screen | | 1.1 |

### What it deliberately does not duplicate

CleanGeek stays in its lane. The rest of the range already covers the neighbouring jobs:

| If you want to | Use |
|---|---|
| See what is eating your disk, visually | [DiskGeek](https://github.com/techygeekshome/DiskGeek) |
| Update your installed software | [AppGeek](https://github.com/techygeekshome/AppGeek) |
| Update your drivers | [DriverGeek](https://github.com/techygeekshome/DriverGeek) |

## Screenshots

<div align="center">

**Clean** — measures first, and removes only what you tick.

<img src="docs/screenshots/clean.png" alt="The Clean screen, showing what each item is worth before anything is removed" width="820">

**The confirmation** — what is about to go, in words, before it goes.

<img src="docs/screenshots/confirm.png" alt="The confirmation strip naming exactly what is about to be removed" width="820">

**Installed** — everything installed, uninstalled through the publisher's own uninstaller.

<img src="docs/screenshots/installed.png" alt="The Installed screen" width="820">

**Startup** — what starts with Windows, and what to leave alone.

<img src="docs/screenshots/startup.png" alt="The Startup screen" width="820">

**Settings** — including a plain list of what CleanGeek will not do.

<img src="docs/screenshots/settings.png" alt="The Settings screen" width="820">

</div>

## Download & run

**[⬇ Download CleanGeek](https://github.com/techygeekshome/CleanGeek/releases/latest)** — Windows 10 or 11, 64-bit.

| File | What it is | Size |
| --- | --- | --- |
| `CleanGeekSetup.exe` | Installer. Start-menu entry, uninstalls cleanly. | 29.1 MB |
| `CleanGeek-portable.exe` | One file. Run it from anywhere, install nothing. | 86.5 MB |
| `SHA256SUMS.txt` | Checksums for both, published with every release. | — |

Nothing else needs installing — .NET is inside the executable.

To verify what you downloaded, in PowerShell:

```powershell
Get-FileHash .\CleanGeekSetup.exe -Algorithm SHA256
```

and compare it against the line in `SHA256SUMS.txt`.

> **First run:** Windows may show a blue *"Windows protected your PC"* box. That is SmartScreen
> reacting to an executable it has not seen before, not a detection — CleanGeek is not code-signed,
> because a certificate costs more per year than this whole range earns. Click **More info** →
> **Run anyway**. The published SHA-256 is there so you never have to take that on trust.

## On the one network call

CleanGeek makes exactly one network request, and only when you press **Check for updates**: a
single unauthenticated GET to GitHub's public releases API, asking whether there is a newer tag
than the build you are running. It sends no machine identifier, no record of what you scanned
and no usage data — GitHub sees an IP address and a user agent, exactly as it would if you
opened the releases page in a browser. It never downloads or installs anything; if there is a
newer version it offers you the release page, and that is all.

Nothing is requested when the app starts. Open it, use it, close it, and it makes no network
connection at all.

If you click a link to our website, the link says which app it came from, so we can count visits.
It says nothing about you, and the app itself sends nothing.

## Build from source

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```powershell
.\build.cmd
```

That builds the solution, runs the checks, and publishes the portable build to
`publish\portable\CleanGeek.exe`. To do the steps yourself:

```powershell
dotnet build CleanGeek.sln -c Release
dotnet run --project tests\CleanGeek.Tests -c Release
```

The rules about what may be deleted live in `src/CleanGeek.Core`, which targets plain `net8.0`
and touches no Windows API, so the checks build and run anywhere — including CI, on a runner
with no files to lose. Everything that talks to Windows is in `src/CleanGeek`.

## Support & contributing

Found a bug or have a request? [Open an issue](https://github.com/techygeekshome/CleanGeek/issues)
or [get in touch](https://techygeekshome.info/contact/?utm_source=github&utm_medium=referral&utm_campaign=cleangeek). Contributions are welcome — see
[CONTRIBUTING.md](CONTRIBUTING.md).

## ☕ Support

If CleanGeek gets you your weekend back, [buy us a coffee](https://ko-fi.com/techygeekshome). It
is never required and nothing is withheld without it.

## Licence

CleanGeek is free software under the **GNU General Public License v3.0** — see [LICENSE](LICENSE)
and [gnu.org](https://www.gnu.org/licenses/gpl-3.0.en.html). Anyone may use, modify and share it;
a distributed modification must publish its source under the same licence.

Free for everyone, including commercial use.

© 2026 TechyGeeksHome.

---

<div align="center">

Made with ❤️ by [**TechyGeeksHome**](https://techygeekshome.info/?utm_source=github&utm_medium=referral&utm_campaign=cleangeek)

[Website](https://techygeekshome.info/?utm_source=github&utm_medium=referral&utm_campaign=cleangeek) · [YouTube](https://www.youtube.com/channel/UCtEuFj1SMLiuRoucD1hv8dA) · [X](https://x.com/TechyGeeks1) · [Facebook](https://www.facebook.com/techygeeks.home) · [Instagram](https://www.instagram.com/andrewarmstrongtgh)

</div>
