using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Added in 2026. Pause, mute, lives, a timer with best times, and Ctrl/Cmd+R in every level.
// It starts by itself, so none of the 2023 scenes had to change.
public class extras : MonoBehaviour
{
    private readonly runclock clock = new runclock(PlayerPrefs.GetFloat, SaveBest);
    private bool isLevel;
    private bool isPaused;
    private bool isMuted;
    private pmoves player;
    private Vector3 startPosition;
    private GUIStyle hud;
    private GUIStyle title;
    private GUIStyle button;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Begin()
    {
        GameObject keeper = new GameObject("extras");
        DontDestroyOnLoad(keeper);
        extras me = keeper.AddComponent<extras>();
        me.isMuted = PlayerPrefs.GetInt("muted", 0) == 1;
        me.ApplyMute();
        SceneManager.sceneLoaded += me.OnSceneLoaded;
        me.OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private static void SaveBest(string key, float seconds)
    {
        PlayerPrefs.SetFloat(key, seconds);
        PlayerPrefs.Save();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SetPaused(false);
        player = FindObjectOfType<pmoves>();
        isLevel = player != null;
        if (isLevel) startPosition = player.transform.position;
        clock.EnterScene(scene.name, isLevel);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            isMuted = !isMuted;
            PlayerPrefs.SetInt("muted", isMuted ? 1 : 0);
            ApplyMute();
        }
        if (!isLevel) return;

        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P)) SetPaused(!isPaused);
        if (isPaused) return;

        clock.Tick(Time.deltaTime);
        bool command = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)
            || Input.GetKey(KeyCode.LeftCommand) || Input.GetKey(KeyCode.RightCommand);
        // Two of the four levels never got ResetPlayer2, and it knows only the left-hand keys.
        if (command && Input.GetKeyDown(KeyCode.R)) player.transform.position = startPosition;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus && isLevel) SetPaused(true);
    }

    private void SetPaused(bool pause)
    {
        isPaused = pause;
        Time.timeScale = pause ? 0f : 1f;
        AudioListener.pause = pause;
        // Otherwise Space during the pause is a jump the moment you go on.
        if (player != null) player.enabled = !pause;
    }

    private void ApplyMute()
    {
        AudioListener.volume = isMuted ? 0f : 1f;
    }

    private void Leave(string scene)
    {
        clock.GiveUp();
        SetPaused(false);
        SceneManager.LoadScene(scene);
    }

    private void OnGUI()
    {
        if (!isLevel) return;
        int size = Mathf.Max(12, Screen.height / 28);
        if (hud == null)
        {
            hud = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, wordWrap = false };
            title = new GUIStyle(hud) { alignment = TextAnchor.MiddleCenter };
            button = new GUIStyle(GUI.skin.button);
        }
        hud.fontSize = button.fontSize = size;
        title.fontSize = size * 2;

        string best = clock.Best > 0f ? "   Best " + runclock.Format(clock.Best) : "";
        string text = "Lives " + deathscript1.LivesLeft + "   " + runclock.Format(clock.Seconds) + best + (isMuted ? "   Muted" : "");
        Rect line = new Rect(size, size / 2f, Screen.width - 2 * size, size * 2);
        // A dark copy underneath, so it can be read on white platforms too.
        GUI.color = Color.black;
        GUI.Label(new Rect(line.x + 2, line.y + 2, line.width, line.height), text, hud);
        GUI.color = Color.white;
        GUI.Label(line, text, hud);

        if (!isPaused) return;
        GUI.color = new Color(0f, 0f, 0f, 0.75f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
        float w = size * 14, h = size * 2.4f, x = (Screen.width - w) / 2f, y = Screen.height / 2f - h * 2f;
        GUI.Label(new Rect(0, y - h * 1.5f, Screen.width, h), "Paused", title);
        if (GUI.Button(new Rect(x, y, w, h), "Continue (Esc)", button)) SetPaused(false);
        if (GUI.Button(new Rect(x, y + h * 1.2f, w, h), "Restart level", button)) Leave(SceneManager.GetActiveScene().name);
        if (GUI.Button(new Rect(x, y + h * 2.4f, w, h), "Main menu", button)) Leave("mainmenu");
        if (GUI.Button(new Rect(x, y + h * 3.6f, w, h), isMuted ? "Sound on (M)" : "Sound off (M)", button))
        {
            isMuted = !isMuted;
            PlayerPrefs.SetInt("muted", isMuted ? 1 : 0);
            ApplyMute();
        }
    }
}

// Times one level. A level ends well when the game goes to any scene but "death" without giving up first.
public class runclock
{
    private readonly Func<string, float, float> load;
    private readonly Action<string, float> save;
    private string level;

    public float Seconds { get; private set; }
    public float Best { get; private set; }

    public runclock(Func<string, float, float> load, Action<string, float> save)
    {
        this.load = load;
        this.save = save;
    }

    public void EnterScene(string scene, bool isLevel)
    {
        if (level != null && scene != "death" && Seconds > 0f && (Best <= 0f || Seconds < Best)) save("best " + level, Seconds);
        level = isLevel ? scene : null;
        Seconds = 0f;
        Best = isLevel ? load("best " + scene, 0f) : 0f;
    }

    public void Tick(float seconds)
    {
        if (level != null) Seconds += seconds;
    }

    public void GiveUp()
    {
        level = null;
    }

    public static string Format(float seconds)
    {
        int tenths = (int)Math.Floor(seconds * 10f + 0.001f);
        return (tenths / 600) + ":" + (tenths / 10 % 60).ToString("00") + "." + (tenths % 10);
    }
}
