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

No Windows build for now: the only one that survived is a truncated upload
missing its compiled code, so it won't run. The source here builds one if you
have Unity 2021.3.15f1.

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
| Arrow keys / A–D | Move |
| Space | Jump — and on the auto-run levels, the first press starts you running |
| G | Toggle glide, mid-air |
| Ctrl+R / Cmd+R | Teleport back to the start of the level |
| Enter | Dismiss a pop-up |

## Things I remember being proud of

- **The death counter is a `static int`.** It survives scene loads, which is how
  the five-strikes rule works across restarts. It also never resets while the
  process is alive, which is a bug, but it's a bug that makes the game harder,
  so.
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

## Opening the project

Built with **Unity 2021.3.15f1**. Open `unity-project/` in Unity Hub with that
version (or let Hub upgrade it and accept that things may shift). The build
scene order is already set in `ProjectSettings/EditorBuildSettings.asset`.

`Library/`, `Logs/`, `obj/` and `UserSettings/` are not committed — Unity
regenerates them on first open, which takes a minute or two.

## Credits

See [CREDITS.md](CREDITS.md) for third-party fonts, music and packages. Those
belong to their authors and are not mine to license.

## License

**Look and play. That's it.** No copying, no modifying, no republishing, no
using bits of it in your own project. See [LICENSE](LICENSE) for the full terms.

---

*Isherveer Bhullar, 2023. Yoobee Colleges, Level 3 Game Development.*
