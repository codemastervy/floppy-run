# Building Floppy Run in CI

These two workflows build the game for Windows and macOS on GitHub's machines,
so nothing gets built or stored on your own computer.

You only do the licence setup **once**. After that, building is one click.

---

## One-time setup: the Unity licence

Unity refuses to run in CI without a licence. A free **Unity Personal** licence
is fine. Getting one into GitHub takes three steps.

### Step 1 — generate the activation request

**This has already been run once, and the file is waiting for you.** Open the
[most recent run of "1. Request Unity licence file"][run], scroll to
**Artifacts** at the bottom, and download **`Unity-activation-file`**. Unzip it;
inside is `Unity_v2021.3.15f1.alf`.

[run]: ../../actions/workflows/activation.yml

Artifacts expire after 7 days. To make a fresh one:

1. Go to the repo's **Actions** tab.
2. Pick **"1. Request Unity licence file"** in the left sidebar.
3. Click **Run workflow → Run workflow**.
4. Wait about three minutes — most of it is pulling the Unity container image.
5. Download the `Unity-activation-file` artifact and unzip it.

> GameCI's old `unity-request-activation-file` action was retired upstream, so
> this workflow runs the Unity editor directly in GameCI's container image with
> `-createManualActivationFile`. Unity's own docs tell you to generate this file
> from Unity Hub on your own computer; doing it in CI means you never have to
> install anything locally.

### Step 2 — swap the `.alf` for a `.ulf`

1. Go to <https://license.unity3d.com/manual>.
2. Sign in with your Unity account (create a free one if you don't have it).
3. Upload the `.alf` file.
4. Choose **Unity Personal Edition**, then pick whichever option applies —
   for a hobby project, *"I don't use Unity in a professional capacity"*.
5. Download the licence file it gives you. It ends in **`.ulf`**.

### Step 3 — add the secrets

Go to **Settings → Secrets and variables → Actions → New repository secret**
and add these three:

| Secret name | Value |
|---|---|
| `UNITY_LICENSE` | The **entire contents** of the `.ulf` file — open it in a text editor, select all, paste. Include the XML, and don't reformat it. |
| `UNITY_EMAIL` | The email address of your Unity account |
| `UNITY_PASSWORD` | That account's password |

> Secrets are encrypted, are not visible once saved, and are not exposed to
> pull requests from forks. They do not appear in build logs.

---

## Building the game

1. **Actions → "2. Build game" → Run workflow.**
2. Leave the release tag as `v1.0` (or type another existing tag).
3. Wait. The first run takes roughly 20–40 minutes because Unity has to
   generate its `Library` folder from scratch; later runs are much faster
   because it gets cached.

When it's done you get:

- `FloppyRun-windows.zip` and `FloppyRun-mac.zip` attached to the release you
  named, replacing whatever was there before, and
- the same two files as workflow artifacts, kept for 14 days.

Both are built from the current `main`, so they include the fixed
`deathscript1` death-counter logic.

---

## If something goes wrong

**"License is not valid" / activation errors** — the most common cause is the
`UNITY_LICENSE` secret being pasted with the XML mangled or truncated. Re-copy
the whole `.ulf` file. If the licence was already activated on a machine, run
Step 1 again to request a fresh one.

**The build runs out of disk space** — the workflow already deletes the
preinstalled .NET and Android SDKs to make room. If it still fails, drop
`StandaloneOSX` from the matrix and build the two platforms in separate runs.

**The macOS build won't open on a Mac** — it isn't signed or notarised, so
Gatekeeper blocks it. Right-click the app → **Open** → **Open**, or run
`xattr -dr com.apple.quarantine "Floppy Run.app"`. The workflow already
restores the executable bit that Unity drops when building macOS from Linux,
which is the other thing that makes a bundle look "damaged".

**A build succeeds but the game misbehaves** — check the run log for the
"Build with Unity" step. Unity reports missing scripts and broken scene
references there as warnings rather than failing the build.
