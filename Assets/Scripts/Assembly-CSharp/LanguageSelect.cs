using UnityEngine;

public class LanguageSelect : MonoBehaviour
{
    // Keep the flag textures and mouse-click event targets from Language.unity.
    public Texture2D title, english, spanish;
    public GUISkin guiSkin;
    public Texture2D[] flagTextures;
    public string[] noticeText, continueText;

    // Visual order in the scene differs from the translation array.
    static readonly int[] grid = {0, 1, 3, 2, 4, 5, 7, 6};
    static readonly string[] flags = {"English","Spanish","Dutch","Norwegian","Polish","Portuguese","Thai","Turkish"};
    static readonly string[] languages = {"English","Español","Nederlands","Norsk","Polski","Português","ไทย","Türkçe"};
    int cell, chosenFrame = -1;
    bool hasSelected;
    GameObject buttons;
    string notice, caption;
    readonly AnniversaryTransition transition = new AnniversaryTransition();

    void Awake()
    {
        Time.timeScale = 1f;
        ConsolePad.Blocked = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
#if UNITY_PS3 && !UNITY_EDITOR
        // This screen has only a transparent black camera and overlay sprites.
        // Draw the same flag textures with independent labels on the console.
        Camera cam = GetComponent<Camera>();
        if (cam) cam.backgroundColor = new Color(.028f,.037f,.05f,1f);
        GameObject canvas = GameObject.Find("Canvas");
        if (canvas) canvas.SetActive(false);
        GameObject events = GameObject.Find("EventSystem");
        if (events) events.SetActive(false);
#else
        buttons = GameObject.Find("Langs");
#endif
        int saved = Mathf.Clamp(PlayerPrefs.GetInt("language", 1), 0, grid.Length - 1);
        cell = System.Array.IndexOf(grid, saved);
        Focus();
    }

    void Focus()
    {
        if (!buttons) return;
        for (int i = 0; i < flags.Length; ++i)
        {
            var flag = buttons.transform.Find(flags[i]);
            if (flag) flag.localScale = Vector3.one * (grid[cell] == i ? 1.08f : .84f);
        }
    }

    void Update()
    {
        if (transition.Busy) { transition.Tick(); return; }
        if (chosenFrame == Time.frameCount) return;
        bool confirm = ConsolePad.Accept || ConsolePad.Start;
        if (hasSelected)
        {
            if (AnniversaryPad.Return)
            {
                hasSelected = false;
                if (buttons) buttons.SetActive(true);
                Focus();
            }
            else if (confirm) transition.Begin("MENU");
            return;
        }
        int x = ConsolePad.X, y = ConsolePad.Y;
        if (y != 0 || x != 0)
        {
            cell = ConsolePad.Wrap(cell / 2 + y, 4) * 2 + ConsolePad.Wrap(cell % 2 + x, 2);
            Focus();
        }
        if (confirm) SetLangDawg(grid[cell]);
    }

    public void SetLangDawg(int lang)
    {
        if (hasSelected || transition.Busy || lang < 0 || lang >= grid.Length) return;
        cell = System.Array.IndexOf(grid, lang);
        PlayerPrefs.SetInt("language", lang);
        notice = noticeText != null && lang < noticeText.Length ? noticeText[lang] : "www.zeoworks.com";
        notice = (notice ?? "").Replace("\\n", "\n");
        caption = continueText != null && lang < continueText.Length ? continueText[lang] : "Continue";
        chosenFrame = Time.frameCount;
        hasSelected = true;
        if (buttons) buttons.SetActive(false);
    }

#if UNITY_PS3 && !UNITY_EDITOR
    GUIStyle text, heading;
    void ConsoleSelector(float cx, float cy, bool es)
    {
        if (text == null)
        {
            text = new GUIStyle(GUI.skin.label);
            text.alignment = TextAnchor.MiddleLeft;
            text.fontSize = Mathf.Clamp(Screen.height / 32, 16, 28);
            text.normal.textColor = Color.white;
            heading = new GUIStyle(text);
            heading.alignment = TextAnchor.MiddleCenter;
        }
        float h = Mathf.Min(Screen.height * .145f, 104);
        float w = Mathf.Min(Screen.width * .42f, h * 3.6f);
        GUI.Label(new Rect(cx-w, cy-3f*h, w*2, h*.8f), es ? "Elige un idioma" : "Choose a language", heading);
        for (int i=0; i<grid.Length; i++)
        {
            int lang = grid[i];
            float x = cx + ((i%2)-1) * w;
            float y = cy + ((i/2)-2) * h;
            Rect tile = new Rect(x+3,y+3,w-6,h-6);
            Color old = GUI.color;
            GUI.color = i == cell ? new Color(.65f,.06f,.055f) : new Color(.09f,.11f,.14f);
            GUI.DrawTexture(tile,Texture2D.whiteTexture);
            GUI.color = old;
            if (flagTextures != null && lang < flagTextures.Length && flagTextures[lang])
                GUI.DrawTexture(new Rect(x+h*.14f,y+h*.14f,h*.72f,h*.72f),flagTextures[lang],ScaleMode.ScaleToFit);
            GUI.Label(new Rect(x+h,y,w-h-8,h),lang==6 ? "Thai" : languages[lang],text);
        }
        DS3Hints.Row(new Rect(cx-w, cy+2.10f*h, w*2, h*.58f),
            es ? "Dpad:Mover|Cross:Elegir|Start:Elegir" : "Dpad:Move|Cross:Select|Start:Select",text.fontSize);
    }
#endif

    void OnGUI()
    {
#if UNITY_PS3 && !UNITY_EDITOR
        GUI.skin = null;
#else
        if (guiSkin) GUI.skin = guiSkin;
#endif
        bool es = grid[cell] == 1;
        if (transition.Draw(es)) return;
        float cx = Screen.width * .5f, cy = Screen.height * .5f;
        if (!hasSelected)
        {
#if UNITY_PS3 && !UNITY_EDITOR
            ConsoleSelector(cx,cy,es);
#else
            GUI.Box(new Rect(cx-120, 12, 240, 32), languages[grid[cell]]);
            DS3Hints.Row(new Rect(cx-214, Screen.height-45, 428, 32),
                es ? "Dpad:Mover|Cross:Elegir|Start:Elegir" : "Dpad:Move|Cross:Select|Start:Select");
#endif
            return;
        }
        float width = Mathf.Min(Screen.width * .85f, 520f);
        GUI.Label(new Rect(cx-width*.5f, cy-120, width, 124), notice);
        if (GUI.Button(new Rect(cx-100, cy+12, 200, 56), caption) && chosenFrame != Time.frameCount)
            transition.Begin("MENU");
        DS3Hints.Row(new Rect(cx-214,cy+84,428,36),
            es ? "Cross:Continuar|Circle:Volver" : "Cross:Continue|Circle:Back");
    }
}

// Request once and draw a frame before streaming the next scene. If Unity
// refuses the load, leave the original controls available for another try.
internal sealed class AnniversaryTransition
{
    string target;
    int requestedFrame;
    AsyncOperation operation;
    float errorUntil;
    public bool Busy { get { return target != null; } }
    public void Begin(string scene)
    {
        if (Busy) return;
        target = scene;
        requestedFrame = Time.frameCount;
        errorUntil = 0f;
    }
    public void Tick()
    {
        if (!Busy || operation != null || requestedFrame == Time.frameCount) return;
        try
        {
            operation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(target);
            if (operation != null) return;
        }
        catch (System.Exception ex) { Debug.LogException(ex); }
        Debug.LogError("Unable to load Anniversary scene " + target);
        target = null;
        errorUntil = Time.realtimeSinceStartup + 5f;
    }
    public bool Draw(bool es)
    {
        if (Busy)
        {
            string label = es ? "Cargando..." : "Loading...";
            if (operation != null) label += "  " + Mathf.RoundToInt(operation.progress * 100f) + "%";
            GUI.Box(new Rect(Screen.width/2-125, Screen.height/2-26,250,52), label);
        }
        else if (Time.realtimeSinceStartup < errorUntil)
            GUI.Box(new Rect(Screen.width/2-180,12,360,40), es ? "Error de carga. Vuelve a intentarlo." : "Load failed. Please try again.");
        return Busy;
    }
}
