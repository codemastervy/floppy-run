# Floppy Run

<img src="artwork/sprites/floply%20pizel%20art%20bigger%20(1).png" width="140" align="right" alt="The player: a pink pixel-art floppy disk with a face">

A 2D platformer about a smiling pink floppy disk trying to get to the end of a
level. I made it in 2023 as coursework for a **Level 3 game development course**
at Yoobee. It was my first real game.

It is not good. That is fine. It's here so it exists somewhere other than a
Google Drive folder.

**[⬇ Download and play it →](../../releases/latest)** — macOS build (Intel and
Apple Silicon). It's ad-hoc signed, not notarised, so right-click → **Open** the
first time or macOS will refuse to launch it.

**No Windows build for now** — the only one that survived is a truncated upload
missing its compiled code. But the full Unity project is here and it opens
straight into the editor, so **if you want it on Windows, Linux, WebGL or
anything else, you can build it yourself.** See [Building it](#building-it).

---

## What it looks like

| | |
|:--:|:--:|
| ![Main menu](screenshots/01-main-menu.png) | ![Rules and bugs](screenshots/02-rules.png) |
| **Main menu.** The title text swivels around a circle in 3D, on a 2D game's UI, and spends half its time facing away from you. | **Rules/Bugs.** Rule 1 is "Don't touch anythng black". The bugs section is a list of things I knew were broken and shipped anyway. |
| ![Tutorial menu](screenshots/03-tutorial-menu.png) | ![Tutorial level](screenshots/04-tutorial-level.png) |
| **Tutorial menu.** Complete with a link to a tutorial website and a plea to subscribe to my YouTube channel. | **Tutorial level.** You, a floppy disk, on a white platform. |
| ![Level 1](screenshots/05-level-1.png) | ![Running](screenshots/06-level-1-running.png) |
| **Level 1.** Note the black spike on the right. See rule 1. | **Running.** Press space once and you keep going. Now it's a timing problem. |

![Death screen](screenshots/07-death.png)

**The death screen**, after five deaths. The typography is doing a lot of work
here.

---

## What it actually is

You are a floppy disk. You run and jump through a corrupted-computer world,
hitting hazards that fling you back to the start point. Die five times and the
game gives up on you and loads the death scene.

Nine scenes ship in the build:

| Scene | What it is |
|---|---|
| `mainmenu` | Title screen |
| `Rules` | How-to-play text |
| `tetorial` | Tutorial level |
| `T Level` | Second tutorial level |
| `level1` | First real level |
| `level 22` | One of two possible second levels |
| `level 2 extremes` | The other one — the game picks at random |
| `death` | You died five times |
| `i won` | You didn't |

The branch between `level 22` and `level 2 extremes` is a literal coin flip on
`Random.Range(0, 2)` when you touch the trigger at the end of level 1. There is
no reason for this. I thought it was a good idea at the time.

## Controls

| Key | Does |
|---|---|
| Space | Jump. The first press starts you running, and you keep running |
| G | Toggle glide, mid-air |
| Ctrl+R / Cmd+R | Teleport back to the start of the level |
| Enter | Dismiss a pop-up |
| Esc or P | Pause: continue, restart the level or go to the main menu |
| M | Sound off and on |

## Things I remember being proud of

- **The death counter is a `static int`.** It survives scene loads, which is how
  the five-strikes rule works. It also never reset while the process was alive,
  so after five deaths *every* hazard sent you to the death scene forever and
  the game could not be finished without quitting the app. That one is fixed
  now — see [Fixes](#fixes-since-2023).
- **Death plays a random voice line** from a list of audio clips, so dying feels
  like being heckled.
- **`ResetPlayer2.cs`** binds Ctrl/Cmd+R to teleport back to the start, because
  I got tired of walking.
- **`PipeScreenSaver`** moves obstacles on a sine/cosine curve with a
  `Mathf.PingPong` on the Z axis, which produces the DVD-logo drift on the
  hazards.
- **`nunu.cs`** swivels menu text around a circle in 3D. On a 2D game's UI.

## Repository layout

```
unity-project/     The full Unity project — open this in the editor
  Assets/          Scripts, scenes, sprites, audio, fonts
  Packages/
  ProjectSettings/
artwork/
  promo/           Promo posters (repeating floppy-face patterns)
  sprites/         Pixel art used in and around the game
  source-psd/      Photoshop sources for the character and props
```

The C# is all flat in `Assets/*.cs` — twenty scripts named things like `t.cs`,
`t1.cs`, `t2.cs`, `t3.cs`, `pp.cs`, `pp1.cs`, `nunu.cs` and `nununu.cs`. Each of
the `t` scripts loads exactly one scene when a button is clicked. I did not know
about parameters yet.

## Building it

The project opens straight into Unity — nothing to restore, no missing
packages, no setup steps.

1. Grab the project. Either clone this repo, or download
   `FloppyRun-unity-project.zip` from the
   [latest release](../../releases/latest) and unzip it.
2. Install **Unity 2021.3.45f2** or a newer 2021.3 version via Unity Hub. The
   project was made with 2021.3.15f1, but games built with that version have a
   security hole in Unity itself (CVE-2025-59489: another program on the same
   computer can make the game run its code). Newer 2021.3.x patch versions open
   the project fine; much newer major versions will upgrade the project and may
   shift things around.
3. Add the `unity-project` folder in Unity Hub and open it. First open takes a
   minute or two while Unity regenerates `Library/`.
4. **File → Build Settings**, pick your platform, **Build**.

The scene list and their order are already set in
`ProjectSettings/EditorBuildSettings.asset`, so the build starts on the main
menu and the level flow works without you configuring anything.

`Library/`, `Logs/`, `obj/` and `UserSettings/` are deliberately not committed —
Unity regenerates them.

**You are welcome to build this for any platform you like** — Windows, Linux,
WebGL, whatever. See [LICENSE](LICENSE) for what you can do with the result.

## Fixes since 2023

The 2023 coursework code is preserved as-is apart from a few things that stopped
it working properly. Everything else — the naming, the structure, the twenty
scripts called `t1` through `t3` — is untouched.

- **`deathscript1.cs` — the game became unwinnable after five deaths.**
  `deathCount` is `static`, which is how the count survives the respawn, but it
  never reset. Once it hit five, every later hazard collision loaded the death
  scene immediately, in every level — including after restarting — until you
  quit the app. It now zeroes in `Awake()`, which every hazard runs when a level
  loads and before any collision is possible, so each attempt gets a fresh five
  lives.
- **`pp.cs` declared `class PipeScreenSaver`**, `Assets/Fpscounter.cs` declared
  `class FPScounter`, and `Assets/livestest.cs` declared `class livetest`. Unity
  requires a `MonoBehaviour`'s class name to match its filename, so all three
  were invisible to the editor and threw errors on open. Classes renamed to
  match their files. None of the three is referenced by any scene, so this
  changes nothing about how the game plays — it just makes the project open
  clean.

- **Links without `http://` or `https://` in front now open with `https://`**
  (`UrlButton.cs`, `Adbutton.cs`).

## Added in 2026

`Assets/extras.cs` adds a pause menu, mute, a line with lives left, a timer and
your best time for each level, and makes Ctrl+R / Cmd+R work in every level (two
of the four never had it). It starts by itself, so the 2023 scenes are unchanged:
delete that file and the old game is back. `dotnet run --project tests` checks the
timer without Unity.

## Credits

See [CREDITS.md](CREDITS.md) for third-party fonts, music and packages. Those
belong to their authors and are not mine to license.

## License

**Look and play. That's it.** No copying, no modifying, no republishing, no
using bits of it in your own project. See [LICENSE](LICENSE) for the full terms.

---

*Isherveer Bhullar, 2023. Yoobee Colleges, Level 3 Game Development.*
