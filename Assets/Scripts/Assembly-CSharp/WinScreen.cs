using UnityEngine;

public class WinScreen : MonoBehaviour
{
	public string congradulations = "Congradulations!\nYou collected all custards!";

	public string mainmenu = "Main Menu";

	public GUISkin guiSkin;

	private void Awake()
	{
		if (PlayerPrefs.GetInt("language") == 1)
		{
			congradulations = "¡Felicidades!\n¡Conseguiste todas las tubipapillas!";
			mainmenu = "Menu Principal";
		}
		if (PlayerPrefs.GetInt("language") == 2)
		{
			congradulations = "Proficiat!\nJe Hebt Alle Custards Verzameld";
			mainmenu = "Menu";
		}
		if (PlayerPrefs.GetInt("language") == 3)
		{
			congradulations = "Gratulerer!\nDu Har Samlet Alle Kakene";
			mainmenu = "Menu";
		}
		if (PlayerPrefs.GetInt("language") == 4)
		{
			congradulations = "Gratulacje!\nZebrałeś/aś wszystkie kremy!";
			mainmenu = "Menu";
		}
		if (PlayerPrefs.GetInt("language") == 5)
		{
			congradulations = "Parabéns!\nVocê Coletou Todas as Custards";
			mainmenu = "Menu";
		}
		if (PlayerPrefs.GetInt("language") == 6)
		{
			congradulations = "ย\u0e34นด\u0e35ด\u0e49วย!\nค\u0e38ณเก\u0e47บค\u0e31สตาร\u0e4cดครบแล\u0e49ว";
			mainmenu = "Menu";
		}
		if (PlayerPrefs.GetInt("language") == 7)
		{
			congradulations = "Aferin!\nBütün Muhallebileri Topladın!";
			mainmenu = "Menu";
		}
		GetComponent<GUIText>().text = congradulations;
	}

	private void OnGUI()
	{
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
		GUI.skin = guiSkin;
		if (ConsolePad.Accept||AnniversaryPad.Return||PadPointer.Button(new Rect(Screen.width / 2 - 200, Screen.height / 2 + 25, 400f, 100f), mainmenu))
		{
			Application.LoadLevel("MENU");
		}
	}
}
