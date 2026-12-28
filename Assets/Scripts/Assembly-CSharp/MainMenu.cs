using System;
using System.Collections.Generic;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
	[Serializable]
	public class serverInfo
	{
		public string serverID;

		public string curPlayers = "-";

		public string maxPlayers = "20";
	}

	public GUISkin menuskin;

	public Texture2D day;

	public Texture2D dusk;

	public Texture2D night;

	private bool isSettings;

	private bool isCredits;

	private bool singlePlayer;

	private bool multiPlayer2;

	private string singleplayer = "Singleplayer";

	private string multiplayer = "Multiplayer";

	private string charactercustomization = "Character Customization";

	private string settings = "Settings";

	private string credits = "Credits";

	private string quit = "Quit";

	private string map = "Map";

	private string totalcustards = "Total Custards";

	private string startgame = "Start Game";

	private string originalmaps = "Original Maps";

	private string back = "Back";

	private string logintozeoworks = "Login To ZeoWorks Account";

	private string mainmenu = "Main Menu";

	private string custards = "Custards";

	private string logout = "Log Out";

	private string resolution = "Screen Resolution";

	private string quality = "Quality";

	private string createdby = "Created By: ";

	private string mappers = "Mapper: ";

	private string assistantmappers = "Menu Soundtrack By: ";

	private string website = "Website: ";

	private string dirx9 = "DirectX 9";

	private string dirx11 = "DirectX 11";

	private string medium = "Medium";

	private string low = "Low";

	private string togglefullscreen = "Toggle Fullscreen";

	private string translation = "Spanish Translation By: ";

	private string thanks = "Special Thanks: ";

	private string specialthanks = "Special thanks goes to the Slendytubbies community that has helped motivate us to make you guys fun free horror games! :)";

	private string scream = "Scream Volume:";

	private float screamvolume;

	private string selectaserver = "Please Select A Server";

	private string server = "Server #";

	public List<serverInfo> Servers;

	public Vector2 scrollPosition = Vector2.zero;

	private void Awake()
	{
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
		if (PlayerPrefs.GetInt("language") == 1)
		{
			singleplayer = "Un jugador";
			multiplayer = "Multijugador";
			charactercustomization = "Customización del Personaje";
			settings = "Opciones";
			credits = "Créditos";
			quit = "Salir";
			map = "Mapa";
			totalcustards = "Cantidad de Tubipapillas";
			startgame = "Iniciar Juego";
			originalmaps = "Mapa Original";
			back = "Volver";
			logintozeoworks = "Iniciar Sesión en ZeoWorks";
			mainmenu = "Menú Principal";
			custards = "Tubipapillas";
			logout = "Cerrar Sesión";
			resolution = "Resolución de Pantalla";
			quality = "Calidad";
			createdby = "Creado Por: ";
			mappers = "Creadores de Mapa: ";
			assistantmappers = "Música del Menú: ";
			website = "Sitio Web: ";
			dirx9 = "DirectX 9";
			dirx11 = "DirectX 11";
			scream = "Volumen de Grito:";
			medium = "Medio";
			low = "Bajo";
			togglefullscreen = "Pantalla Completa";
			translation = "Traducción en español por: ";
			thanks = "Agradecimientos Especiales: ";
			specialthanks = "Agradecemos especialmente a la comunidad de Slendytubbies que ha ayudado a motivarnos para hacer juegos de terror gratis y divertidos para ustedes! :)";
			selectaserver = "Por Favor Selecciona Un Servidor";
			server = "Servidor #";
		}
		if (PlayerPrefs.GetInt("language") == 2)
		{
			singleplayer = "Singleplayer";
			multiplayer = "Multiplayer";
			charactercustomization = "Custom Skin Personage";
			settings = "Instellingen";
			credits = "Credits";
			quit = "Stoppen";
			map = "Mapa";
			totalcustards = "Cantidad de Tubipapillas";
			startgame = "Speel";
			originalmaps = "Mapa Original";
			back = "Terug";
			logintozeoworks = "Iniciar Sesión en ZeoWorks";
			mainmenu = "Hoofdmenu";
			custards = "Custards";
			logout = "Cerrar Sesión";
			resolution = "Scherm Resolutie";
			quality = "Kwaliteit";
			createdby = "Gemaakt Door: ";
			mappers = "Mapper: ";
			assistantmappers = "Menu Soundtrack Door: ";
			website = "Website: ";
			dirx9 = "DirectX 9";
			dirx11 = "DirectX 11";
			scream = "Schreeuw Volume:";
			medium = "Medium";
			low = "Low";
			togglefullscreen = "Volledig Scherm";
			translation = " ";
			thanks = "Speciale Dank: ";
			specialthanks = "Speciale dank gaat uit naar de Slendytubbies community die ons gemotiveerd hebben om leuke, gratis horror games voor jullie te maken! :)";
			selectaserver = "Gelieve een Server Te Kiezen";
			server = "Server #";
		}
		if (PlayerPrefs.GetInt("language") == 3)
		{
			singleplayer = "Enspiller";
			multiplayer = "Multiplayer";
			charactercustomization = "Karakter Tilpasset Hud";
			settings = "Innstillinger";
			credits = "Kreditt";
			quit = "Avslutt";
			map = "Mapa";
			totalcustards = "Kake Beløp";
			startgame = "Speel";
			originalmaps = "Mapa Original";
			back = "Tilbake";
			logintozeoworks = "Iniciar Sesión en ZeoWorks";
			mainmenu = "Hovedmenyen";
			custards = "Custards";
			logout = "Cerrar Sesión";
			resolution = "Skjermoppløsning";
			quality = "Kvalitet";
			createdby = "Laget av: ";
			mappers = "Mapper: ";
			assistantmappers = "Meny musikk av: ";
			website = "Nettsted: ";
			dirx9 = "DirectX 9";
			dirx11 = "DirectX 11";
			scream = "Skrikevolum:";
			medium = "Medium";
			low = "Low";
			togglefullscreen = "Veksle Fullskjerm";
			translation = " ";
			thanks = "Spesiell Takk: ";
			specialthanks = "En spesiell takk til Slendytubbies samfunnet som hjalp med å motivere oss til å fortsette å lage morsomme gratis skrekk spill! :)";
			selectaserver = "Velg En Server";
			server = "Server #";
		}
		if (PlayerPrefs.GetInt("language") == 4)
		{
			singleplayer = "Tryb jednoosobowy";
			multiplayer = "Tryb wieloosobowy";
			charactercustomization = "Zmiana skórki";
			settings = "Opcje";
			credits = "Twórcy";
			quit = "Wyjdź";
			map = "Mapa";
			totalcustards = "Kake Beløp";
			startgame = "Speel";
			originalmaps = "Mapa Original";
			back = "Cofnij";
			logintozeoworks = "Iniciar Sesión en ZeoWorks";
			mainmenu = "Menu głowne";
			custards = "Custards";
			logout = "Cerrar Sesión";
			resolution = "Rozdzielczość ekranu";
			quality = "Jakość";
			createdby = "Stworzone przez: ";
			mappers = "Mapa stworzona przez: ";
			assistantmappers = "Soundtrack stworzony przez: ";
			website = "Website: ";
			dirx9 = "DirectX 9";
			dirx11 = "DirectX 11";
			scream = "Głośność krzyku:";
			medium = "Medium";
			low = "Low";
			togglefullscreen = "Włącz pełny ekran";
			translation = " ";
			thanks = "Specjalne podziękowania: ";
			specialthanks = "Specjalne podziękowania dla społeczności Slendytubbies, która pomogła zmotywować nas aby tworzyć dla was fajne darmowe gry horror! :D";
			selectaserver = " Prosze wybrać serwer";
			server = "Serwer #";
		}
		if (PlayerPrefs.GetInt("language") == 5)
		{
			singleplayer = "Singleplayer";
			multiplayer = "Multiplayer";
			charactercustomization = "Skin Customizada do Personagem";
			settings = "Configurações";
			credits = "Créditos";
			quit = "Sair";
			map = "Map";
			totalcustards = "Kake Beløp";
			startgame = "Speel";
			originalmaps = "Mapa Original";
			back = "Voltar";
			logintozeoworks = "Iniciar Sesión en ZeoWorks";
			mainmenu = "Menu Principal";
			custards = "Custards";
			logout = "Cerrar Sesión";
			resolution = "Resolução de Tela";
			quality = "Qualidade";
			createdby = "Criado Por: ";
			mappers = "Mapper: ";
			assistantmappers = "Trilha Sonora do Menu por: ";
			website = "Website: ";
			dirx9 = "DirectX 9";
			dirx11 = "DirectX 11";
			scream = "Volume do Grito:";
			medium = "Medium";
			low = "Low";
			togglefullscreen = "Alternar Tela Cheia";
			translation = " ";
			thanks = "Agradecimentos Especiais: ";
			specialthanks = "Agradecimentos especiais vão para a comunidade Slendytubbies que tem nos motivado a fazer para vocês divertidos jogos de terror grátis! :)";
			selectaserver = "Por Favor Selecione um Servidor";
			server = "Servidor #";
		}
		if (PlayerPrefs.GetInt("language") == 6)
		{
			singleplayer = "เล\u0e48นคนเด\u0e35ยว";
			multiplayer = "เล\u0e48นหลายคน";
			charactercustomization = "ปร\u0e31บแต\u0e48งสก\u0e34นต\u0e31วละคร";
			settings = "ต\u0e31\u0e49งค\u0e48า";
			credits = "เครด\u0e34ต";
			quit = "ออก";
			map = "Map";
			totalcustards = "Kake Beløp";
			startgame = "Speel";
			originalmaps = "Mapa Original";
			back = "กล\u0e31บ";
			logintozeoworks = "Iniciar Sesión en ZeoWorks";
			mainmenu = "เมน\u0e39หล\u0e31ก";
			custards = "Custards";
			logout = "Cerrar Sesión";
			resolution = "ขนาดของหน\u0e49าจอ";
			quality = "ความคมช\u0e31ด";
			createdby = "สร\u0e49างโดย: ";
			mappers = "คนทำแผนท\u0e35\u0e48: ";
			assistantmappers = "เพลงประกอบเมน\u0e39โดย: ";
			website = "เว\u0e47บไซต\u0e4c: ";
			dirx9 = "DirectX 9";
			dirx11 = "DirectX 11";
			scream = "เส\u0e35ยงกร\u0e35ดร\u0e49อง:";
			medium = "Medium";
			low = "Low";
			togglefullscreen = "ปร\u0e31บเป\u0e47นเต\u0e47มจอ";
			translation = " ";
			thanks = "ขอบค\u0e38ณอย\u0e48างส\u0e39ง: ";
			specialthanks = "ขอขอบค\u0e38ณ Slendytubbies community อย\u0e48างส\u0e39งท\u0e35\u0e48ช\u0e48วยกระต\u0e38\u0e49นให\u0e49พวกเราสร\u0e49างเกมสยองขว\u0e31ญสน\u0e38กๆให\u0e49พวกค\u0e38ณ! :)";
			selectaserver = "โปรดเล\u0e37อกเซ\u0e34ร\u0e4cฟเวอร\u0e4c";
			server = "เซ\u0e34ร\u0e4cฟเวอร\u0e4c #";
		}
		if (PlayerPrefs.GetInt("language") == 7)
		{
			singleplayer = "Tek oyunculu";
			multiplayer = "Çok oyunculu";
			charactercustomization = "Karakter görünümü";
			settings = "Ayarlar";
			credits = "Oyunu Yapanlar";
			quit = "Çık";
			map = "Map";
			totalcustards = "Kake Beløp";
			startgame = "Speel";
			originalmaps = "Mapa Original";
			back = "Geri";
			logintozeoworks = "Iniciar Sesión en ZeoWorks";
			mainmenu = "Ana Menü";
			custards = "Custards";
			logout = "Cerrar Sesión";
			resolution = "Ekran Büyüklüğü";
			quality = "Kalite";
			createdby = "Oyunu Yapan: ";
			mappers = "Harita yapıcı: ";
			assistantmappers = "Menü sesleri: ";
			website = "Web sitesi: ";
			dirx9 = "DirectX 9";
			dirx11 = "DirectX 11";
			scream = "Çığlık Sesi:";
			medium = "Medium";
			low = "Low";
			togglefullscreen = "Tam Ekranı Aç";
			translation = " ";
			thanks = "Özel teşekkürler: ";
			specialthanks = "Özel teşekkürler bizin size ücretsiz korku oyunu yapmamıza motive eden Slendytubbies Topluluğu :)";
			selectaserver = "Lütfen Bir Sunucu Seçin";
			server = "Sunucu #";
		}
		screamvolume = PlayerPrefs.GetFloat("ScreamVolume");
	}

	private void Start()
    {
        Time.timeScale=1f;ConsolePad.Blocked=false;
        ConsolePad.Sensitivity=Mathf.Clamp(PlayerPrefs.GetFloat("AE_Sens",1),.5f,2);
        ConsolePad.Invert=PlayerPrefs.GetInt("AE_Invert",0)!=0;
        AudioListener.volume=Mathf.Clamp01(PlayerPrefs.GetFloat("AE_Vol",AudioListener.volume));
    }
    void SaveOptions(){
        PlayerPrefs.SetFloat("AE_Sens",ConsolePad.Sensitivity);PlayerPrefs.SetInt("AE_Invert",ConsolePad.Invert?1:0);
        PlayerPrefs.SetFloat("AE_Vol",AudioListener.volume);PlayerPrefs.Save();
    }
    readonly AnniversaryTransition transition = new AnniversaryTransition();
    void Enter(int map){
        if(transition.Busy)return;
        PlayerPrefs.SetInt("mapID",map);
        if(PlayerPrefs.GetInt("custardamount",0)<1)PlayerPrefs.SetInt("custardamount",10);
        transition.Begin("SinglePlayer");
    }

	private void Update()
	{
        if(transition.Busy){transition.Tick();return;}
        if(AnniversaryPad.Return){if(isSettings)SaveOptions();singlePlayer=isSettings=isCredits=multiPlayer2=false;}
	}

	private void OnGUI()
	{
		GUI.skin = menuskin;
        if(transition.Draw(PlayerPrefs.GetInt("language")==1))return;
        AnniversaryPad.Begin(singlePlayer?1:isSettings?2:isCredits?3:0);
		if (!isSettings && !isCredits && !singlePlayer && !multiPlayer2)
		{
			GUI.Box(new Rect(10f, Screen.height - 250, 290f, 230f), mainmenu);
            DS3Hints.Row(new Rect(18,Screen.height-292,280,36),PlayerPrefs.GetInt("language")==1?"Dpad:Mover|Cross:Elegir":"Dpad:Move|Cross:Select",16);
			if (AnniversaryPad.Button(new Rect(20f, Screen.height - 230, 270f, 40f), singleplayer))
			{
				PhotonNetwork.offlineMode = true;
				singlePlayer = true;
			}
			if (AnniversaryPad.Button(new Rect(20f, Screen.height - 190, 270f, 40f), multiplayer+"  /  Lobbies"))
			{
				PhotonNetwork.offlineMode = false;
				transition.Begin("Lobby");
			}
			if (AnniversaryPad.Button(new Rect(20f, Screen.height - 150, 270f, 40f), settings))
			{
				isSettings = true;
			}
			if (AnniversaryPad.Button(new Rect(20f, Screen.height - 110, 270f, 40f), credits))
			{
				isCredits = true;
			}
			if (AnniversaryPad.Button(new Rect(20f, Screen.height - 70, 270f, 40f), quit))
			{
				Application.Quit();
			}
		}
		if (singlePlayer)
		{
			if (AnniversaryPad.Button(new Rect(10f, 10f, 120f, 60f), back))
			{
				isSettings = false;
				isCredits = false;
				singlePlayer = false;
			}
			if (AnniversaryPad.Button(new Rect(Screen.width / 2 - 225, Screen.height / 2 - 50, 150f, 150f), day))
			{
				Enter(0);
			}
			if (AnniversaryPad.Button(new Rect(Screen.width / 2 - 75, Screen.height / 2 - 50, 150f, 150f), dusk))
			{
				Enter(1);
			}
			if (AnniversaryPad.Button(new Rect(Screen.width / 2 + 75, Screen.height / 2 - 50, 150f, 150f), night))
			{
				Enter(2);
			}
		}
		if (isSettings){
            int x=Screen.width/2-175,y=Screen.height/2-140;
            GUI.Box(new Rect(x-15,y-40,380,325),settings);
            if(AnniversaryPad.Button(new Rect(x,y,350,48),"Sensibilidad   "+Mathf.RoundToInt(ConsolePad.Sensitivity*100)+"%"))
                ConsolePad.Sensitivity=ConsolePad.Sensitivity>=2?.5f:ConsolePad.Sensitivity+.25f;
            if(AnniversaryPad.Button(new Rect(x,y+55,350,48),"Invertir Y   "+(ConsolePad.Invert?"Si":"No")))ConsolePad.Invert=!ConsolePad.Invert;
            if(AnniversaryPad.Button(new Rect(x,y+110,350,48),"Volumen   "+Mathf.RoundToInt(AudioListener.volume*100)+"%"))
                AudioListener.volume=AudioListener.volume>=.99f?0:AudioListener.volume+.1f;
            if(AnniversaryPad.Button(new Rect(x,y+165,350,48),back)){SaveOptions();isSettings=false;}
            DS3Hints.Row(new Rect(x,y+224,350,50),PlayerPrefs.GetInt("language")==1?"L1:Correr|R3:HD / Clásico|Triangle:Luz":"L1:Run|R3:HD / Classic|Triangle:Light");
        }
        if (isCredits)
		{
			if (AnniversaryPad.Button(new Rect(10f, 10f, 120f, 60f), back))
			{
				isSettings = false;
				isCredits = false;
			}
			GUI.Box(new Rect(Screen.width / 2 - 200, Screen.height / 2 - 200, 400f, 410f), credits);
			GUI.skin = null;
			GUI.Label(new Rect(Screen.width / 2 - 190, Screen.height / 2 - 170, 300f, 370f), "<b>" + createdby + "\n<color=red>Sean Toman</color>\n\n" + mappers + "\n<color=red>Sean Toman</color>\n\n" + assistantmappers + "\n<color=red>Santiago Porro (Santikun)</color>\n\n" + translation + "\n<color=red>Santiago Porro (Santikun)</color>\n\n" + website + "\n<color=red>www.zeoworks.com</color>\n<color=red>www.zeogames.net</color>\n\n" + thanks + "\n<color=red>" + specialthanks + "</color></b>");
		}
        AnniversaryPad.End();
	}
}

