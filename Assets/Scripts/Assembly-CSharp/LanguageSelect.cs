using UnityEngine;

public class LanguageSelect : MonoBehaviour
{
	public Texture2D title;

	public Texture2D english;

	public Texture2D spanish;

	public GUISkin guiSkin;

	public string[] noticeText;

	public string[] continueText;

	private string notice = "Notice: This game was downloaded from ZeoGames.net/ZeoWorks.com.\nPlease do not re-upload, If you downloaded the game from any other website, please report it to us on our Facebook page (link on the menu).";

	private string continue1 = "Continue";

	private bool hasSelected;

	private void Awake()
	{
		if (PlayerPrefs.GetInt("language") == 1)
		{
			notice = "Aviso: Este juego ha sido descargado de ZeoGames.net/ZeoWorks.com.\nPor favor no re-subir. Si descargaste este juego de otro sitio web, por favor reportenlo en nuestra página de Facebook (link en el menu).";
			continue1 = "Continuar";
		}
	}

	int selected=1;
    readonly string[] languages={"English","Español","Nederlands","Norsk","Polski","Português","ไทย","Türkçe"};
    void Update(){
        if(!hasSelected){
            selected=ConsolePad.Wrap(selected+ConsolePad.X+ConsolePad.Y,8);
            if(ConsolePad.Accept)SetLangDawg(selected);
        }else if(ConsolePad.Accept)Application.LoadLevel(1);
    }
    private void OnGUI()
	{
		GUI.skin = guiSkin;
        if(!hasSelected)GUI.Box(new Rect(Screen.width/2-160,Screen.height-69,320,46),"<   "+languages[selected]+"   >    X");
		if (hasSelected)
		{
			GUI.Label(new Rect(Screen.width / 2 - 200, Screen.height / 2 - 75, 400f, 75f), notice);
			if (GUI.Button(new Rect(Screen.width / 2 - 100, Screen.height / 2 + 10, 200f, 60f), continue1))
			{
				Application.LoadLevel(1);
			}
		}
	}

	private void SetLanguageEnglish()
	{
		if (!Application.isMobilePlatform)
		{
			PlayerPrefs.SetInt("language", 0);
		}
	}

	private void SetLanguageSpanish()
	{
		if (!Application.isMobilePlatform)
		{
			PlayerPrefs.SetInt("language", 1);
		}
	}

	public void SetLangDawg(int lang)
	{
		if(hasSelected)return; var buttons=GameObject.Find("Langs");if(buttons)buttons.SetActive(false);
		PlayerPrefs.SetInt("language", lang);
		if(lang<noticeText.Length)notice = noticeText[lang];
		if(lang<continueText.Length)continue1 = continueText[lang];
		hasSelected = true;
	}
}
