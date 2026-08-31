# Building Floppy Run in CI

These two workflows build the game for Windows and macOS on GitHub's machines,
so nothing gets built or stored on your own computer.

You only do the licence setup **once**. After that, building is one click.

---

## One-time setup: the Unity licence

Unity refuses to run in CI without a licence. A free **Unity Personal** licence
is fine. Getting one into GitHub takes three steps.

### Step 1 — generate the activation request

1. Go to the repo's **Actions** tab.
2. Pick **"1. Request Unity licence file"** in the left sidebar.
3. Click **Run workflow → Run workflow**.
4. When it finishes (about a minute), open the run and download the
   **`Unity-activation-file`** artifact from the Artifacts section at the
   bottom.
5. Unzip it. Inside is a file ending in **`.alf`**.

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
