<h1 align="center"><sub><sup><sub>&emsp;&emsp;&emsp;&emsp;</sub></sup></sub>AUTOCAT <sub><sup><sub>by <a href="https://pixelincorp.com/">PIXEL</a></sub></sup></sub></h1>

<p align="center">Mod and automation guide for <b>Bongo Cat</b>.</p>
<p align="center"><b>English</b> | <a href="README.uk.md">Українська</a> | <a href="README.ru.md">Русский</a></p>

<h2>🎮 What can the mod do?</h2>

- 🛡️ **Anti-Spy**: stops the game's built-in keyboard and mouse polling. Instead of ~62.5 checks per second (every 16 ms), it makes 0 system calls. That hides your real input from the game and lowers background CPU usage and system wakeups.
- 👆 **Auto-click** (two modes):
  - *Normal (1 key)*: `30-3600` clicks/min range with toggleable human typing simulation (pauses for spaces and short thinking breaks, then catches back up).
  - *Boost (multi-click)*: direct stream with no pauses, `1000-800 000` clicks/min.
  - Dual-thumb slider for setting the range (join both thumbs at one point to lock a fixed speed with no randomness).
- 🎁 **Auto-chest**: separate toggles for cosmetics and emotes.
- 💬 **Auto-emote**: consumables and snowballs are skipped automatically.
- 📦 **Auto-craft**: quality filter and background crafting without opening the menu.
- ⚙️ **Built-in menu (`Insert`)**: opens only while the game window is focused (the hotkey can be rebound in `AUTOCAT.cfg`).

<p align="center"><img src="png/EN.png" width="380" alt="AUTOCAT Menu (EN)" /></p>

> [!TIP]
> The mod beats manual **`Assembly-CSharp.dll`** editing: original game files stay untouched, so Steam updates never wipe it. Each module is also isolated. If a new patch breaks one feature, the game will not crash and the rest keep working.

<br>

<h2>🚀 Method 1 - install the AUTOCAT mod</h2>

There are no prebuilt `.zip` archives or third-party binaries in this repo. The mod loader comes straight from the official UnityDoorstop GitHub, and **`AUTOCAT.dll`** in **Releases** is built automatically by **GitHub Actions** from the open source code here. If you want to double-check everything yourself, you can build it in a couple of clicks via a fork.

To open the game folder quickly in Steam: right-click **Bongo Cat** in your library -> **Manage** -> **Browse local files**.

1. **Install the UnityDoorstop loader**:
   - Open https://github.com/NeighTools/UnityDoorstop/releases
   - Expand **Assets** under the latest release and download the Windows archive: **`doorstop_win_release_X.X.X.zip`** (for example, `doorstop_win_release_4.6.0.zip`).
   - Open the archive, go into the **`x64`** folder (not `x86`!), and extract **only `winhttp.dll`** into the game root folder (next to `BongoCat.exe`).
   - You do not need `doorstop_config.ini` or `.doorstop_version` from that archive (if you extracted them by mistake, just replace `doorstop_config.ini` in the next step).
2. **Download the mod files from AUTOCAT Releases**:
   - Open https://github.com/pixelincorp/AUTOCAT/releases and download both files from the latest release: **`doorstop_config.ini`** and **`AUTOCAT.dll`** (`AUTOCAT.dll` in Releases is built automatically by GitHub Actions; you can also build it yourself via a fork, see below).
   - Put **`doorstop_config.ini`** into the game root folder (next to `BongoCat.exe` and `winhttp.dll`).
   - Create an **`AUTOCAT`** folder in the game root and put **`AUTOCAT.dll`** inside it.

Your game folder should look like this:

```text
BongoCat/
├── BongoCat.exe
├── winhttp.dll              (from UnityDoorstop archive, x64 folder)
├── doorstop_config.ini      (from AUTOCAT Releases)
└── AUTOCAT/
    └── AUTOCAT.dll          (from AUTOCAT Releases)
```

3. **Launch BongoCat**, click the window or the cat (so the game gets focus), and press **Insert**.

### 🔨 Build AUTOCAT.dll yourself via GitHub
1. Click **Fork** in the top right corner of this repo to make a copy on your account.
2. Open the **Actions** tab in your fork (if GitHub asks to enable Workflows, click the green button).
3. Select **Build AUTOCAT** -> **Run workflow** and wait for the build to finish (~30 seconds).
4. Open the completed run and download **`AUTOCAT.dll`** from **Artifacts** (no Visual Studio or .NET install needed on your PC).

### 🔄 How to update
The mod checks for updates automatically at startup and every 5 minutes. When a new version is out, an **`Update vX.Y.Z`** button appears at the bottom of the menu; clicking it opens the latest release page on GitHub.

1. Close **BongoCat**.
2. Download the latest **`AUTOCAT.dll`** from **Releases** and replace `.../BongoCat/AUTOCAT/AUTOCAT.dll`. (If you build via your own fork, click **Sync fork** -> **Update branch** on your fork's main page first to pull the latest code, then run **Build AUTOCAT** again.)
3. Leave `winhttp.dll`, `doorstop_config.ini`, and your settings in `AUTOCAT.cfg` alone; everything is preserved.

### 🗑️ Uninstall
Remove **`winhttp.dll`**, **`doorstop_config.ini`**, and the **`AUTOCAT/`** folder from the game root. BongoCat itself is not modified.

### 📁 Config and log
After launch, two files appear automatically in `.../BongoCat/AUTOCAT/`:
- **`AUTOCAT.cfg`** (all menu and module settings). This is also where you can change the menu hotkey: under `[General]`, find `MenuKey = Insert`, set it to any Unity `KeyCode` (for example, `Home`, `End`, `F9`, `F10`), and restart the game.
- **`autocat.log`** (startup log and module errors if a patch breaks something).

<br>

<h2>Method 2 - manual editing via dnSpy</h2>

If you would rather skip the mod and loader, you can edit the game DLL directly. Features are hardcoded here (no menu or background craft), and you have to redo the edits whenever Steam updates **`Assembly-CSharp.dll`**.

1. Download and extract dnSpy: https://github.com/dnSpyEx/dnSpy/releases/download/v6.5.1/dnSpy-net-win64.zip
2. Run **`dnSpy.exe`**.

> [!CAUTION]
> **You will have to repeat the steps below every time Steam updates the game (specifically the Assembly-CSharp.dll file).**

3. Open **`Assembly-CSharp.dll`** from `.../BongoCat/BongoCat_Data/Managed/`.
4. On the left, expand `Assembly-CSharp -> Assembly-CSharp.dll` and pick the class you need (see the sections below).
5. Right-click it -> **"Edit Method (C#)..."**.
6. Apply your changes and click **"Compile"**.
7. Save the file itself: top menu **File -> Save Module...**, then **OK**.
8. Close dnSpy and launch the game.

<br><br><br>
<h1 align="center">AUTOCHEST</h1>

<p>Add this line to BongoCat > Shop > TimerUpdate:</p>

```
this._shopItem.Buy();
```
<p>In code:</p>
<img width="1300" height="730" alt="image" src="https://github.com/user-attachments/assets/4d036fe1-48b0-49a0-97d2-d4dc461f8dca" />
<br><br><br>
			
<h1 align="center">AUTOCLICK</h1>

>Pressing **Numpad 5** toggles between "one random key" (225,000 clicks/h) and "220 keys" (all keys the game recognizes, 49,500,000 clicks/h). The interval is configured below in "AUTOCLICK TIMING".
<p>Add these lines to GlobalKeyHook > WinKeyHook > ProcessInput:</p>

```
public static bool ActivateAllMode = false;
```
```
if (GetAsyncKeyState(0x65) != 0)
{
	System.Threading.Thread.Sleep(150);
	ActivateAllMode = !ActivateAllMode;
}
```
```
if (ActivateAllMode)
{
	pressedCount = WinKeyHook.BUTTONS.Length;
}
else
{
	pressedCount = 1;
}
```
<p>In code:</p>
<img width="1300" height="811" alt="1" src="https://github.com/user-attachments/assets/ecef8508-f833-4232-91b3-67d09f0d4f74" />
<p align="center">╚═══ AUTOCLICK TIMING ═══╝</p>

>Optional step. By default the game polls clicks every 16 ms. If you only care about drops rather than farming achievements, raise the interval and randomize it (input simulation). The snippet below uses ```System.Random().Next(110, 1100)``` for a 110-1100 ms range, which is enough for two gifts every half hour in "one random key" mode.
<p>Add these lines to BongoCat.OSSpecific > GlobalKeyHook > Process:</p>

```
int randomInterval = new System.Random().Next(110, 1100);
this._timer?.Change(randomInterval, randomInterval);
```
<p>In code:</p>
<img width="1300" height="730" alt="image" src="https://github.com/user-attachments/assets/a5af2acd-517f-4294-9cdc-405d208a1be0" />
<br><br><br>

<h1 align="center">EMOTES</h1>

>By default ```UnityEngine.Random.Range(30, 300)``` sets a random delay from 30 to 300, around 1,309 emotes/h (input simulation). The check runs every frame, so the actual rate depends on your in-game FPS.
The formula is simple: interval value / your FPS = delay in seconds.

>Example for ```UnityEngine.Random.Range(1, 250)``` at 60 FPS:  
      Min (1): $1 / 60 = ~0.016$ sec.  
      Max (250): $250 / 60 = ~4.16$ sec.  
>So emotes trigger randomly every 0.016-4.16 sec (~1,724 emotes/h). If your FPS drops below 60, the timing shifts too. Adjust the numbers and the game's FPS cap as you like.
<p>Add these lines at the top of -> EmoteDonut > Update:</p>

```
if (this._entries.Count > 0)
{
    int counter = PlayerPrefs.GetInt("AutoClickCounter", -1);
    if (counter < 0)
    {
        counter = UnityEngine.Random.Range(30, 300);
    }
    counter--;
    PlayerPrefs.SetInt("AutoClickCounter", counter);

    if (counter < 0)
    {
        var entries = new System.Collections.Generic.List<EmoteDonutEntry>();
        foreach (EmoteDonutEntry e in this._entries)
        {
            if (e.SteamItem != null && !e.SteamItem.IsConsumable && this.emoteSpawner.GetBehaviorOverride(e.SteamItem.Id) != BongoCat.Emotes.EmoteBehaviorOverride.Snowball)
            {
                entries.Add(e);
            }
        }
        if (entries.Count > 0)
        {
            var randomEmote = entries[UnityEngine.Random.Range(0, entries.Count)];
            randomEmote.SpawnEmoteParticle();
        }
    }
}
```
<p>In code:</p>
<img width="1300" height="730" alt="image" src="https://github.com/user-attachments/assets/689e943c-23dd-4e2a-811f-4616065f9e9d" />
<br><br><br>

<h1 align="center">AUTOCRAFT</h1>

>Crafting starts automatically as soon as you open the "Exchange" tab and runs on the currently selected category (cosmetics or emotes). No extra clicks needed.
<p>Add these lines to BongoCat > ItemExchange > OpenExchange:</p>

```
base.StartCoroutine(((Func<IEnumerator>)(() => {
    IEnumerator routine() {
        yield return new WaitForSeconds(0.5f);
        QualityCategory quality;
        while (this.IsVisible && this.TryGetFillableQuality(this.CurrentTabGroup, out quality)) {
            if (this._isExchanging) {
                yield return new WaitUntil(() => !this._isExchanging);
                continue;
            }
            this.SlotDuplicates();
            this.UpdateInteractable();
            if (!this._exchangeButton.interactable) break;
            this.TryExchange();
            yield return new WaitUntil(() => !this._isExchanging);
            yield return new WaitForSeconds(0.5f);
        }
    }
    return routine();
}))());
```
<p>In code:</p>
<img width="1300" height="730" alt="image" src="https://github.com/user-attachments/assets/693938b6-bd15-4753-bb4e-6aa1b0949cbd" />
