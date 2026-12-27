using System;
using System.Collections;
using System.Collections.Generic;
using ExitGames.Client.Photon;
using Photon;
using UnityEngine;

public class ConnectMenu : Photon.MonoBehaviour
{
	[Serializable]
	public class AllMaps
	{
		public string mapName;

		public Texture2D mapPreview;
	}

	public GUISkin guiSKin;

	public Texture blackScreen;

	public Texture top;

	public Texture bottom;

	public bool maxplayers2;

	public int roundDuration = 600;

	private List<int> maxPlayersOptions = new List<int>();

	public List<AllMaps> allMaps;

	public string totplayers = "25";

	private string newRoomName;

	private string playerName;

	public int maxPlayers;

	private int selectedMap;

	private string gameMode;

	private string deathmatch = "Versus";

	private string teamdeathmatch = "Co-op";

	private string privateword = "Private";

	private bool hidedeathmatch;

	private bool privatematch;

	private Vector2 scroll;

	private Vector2 mapScroll;

	private float fadeValue;

	private int fadeDir;

	private RoomInfo[] allRooms;

	private bool createRoom;

	private bool connectingToRoom;

	private string connecting = "Connecting...";


	private string joinroom = "Join Room";

	private string noroomscreated = "No rooms created...";

	private string createroom = "Create Room";

	private string playername = "Player Name: ";

	private string roomname = "Room Name: ";

	private string custardamount = "Custard Amount: ";

	private string returntolobby = "Return To Lobby";

	

	private string loading = "Cargando...";

	private string mainmenu = "Main Menu";

	private string privateroomName = "Private Room Name: ";

	private void Awake()
	{
		PhotonNetwork.offlineMode = false;
		if (PlayerPrefs.GetInt("language") == 1)
		{
			mainmenu = "Menu Principal";
			connecting = "Conexión...";
			joinroom = "Unirse";
			noroomscreated = "No hay habitaciones creadas...";
			createroom = "Crear Sala";
			playername = "nombre del jugador: ";
			roomname = "Nombre de sala ";
			custardamount = "Cantidad Tubipapillas: ";
			returntolobby = "Volver al Lobby";
			loading = "Cargando...";
			privateword = "Privado";
			privateroomName = "Nombre de Sala Privada: ";
		}
		if (PlayerPrefs.GetInt("language") == 2)
		{
			mainmenu = "Hoofdmenu";
			connecting = "Aan het Verbinden...";
			joinroom = "Toevoegen";
			noroomscreated = "Geen rooms aangemaakt...";
			createroom = "Maak Room aan";
			playername = "Speler naam: ";
			roomname = "Room naam: ";
			custardamount = "Hoeveelheid Custard: ";
			returntolobby = "Keer terug naar Lobby";
			loading = "Aan het Laden...";
			privateword = "Private";
			privateroomName = "Private Room Naam: ";
		}
		if (PlayerPrefs.GetInt("language") == 3)
		{
			mainmenu = "Hovedmenyen";
			connecting = "Kobler til...";
			joinroom = "<size=8>Bli Med I Rommet</size>";
			noroomscreated = "Ingen rom laget...";
			createroom = "Lag Rom";
			playername = "Spillernavn: ";
			roomname = "Romnavn: ";
			custardamount = "Kake Beløp: ";
			returntolobby = "Returner Til Lobbyen";
			loading = "Laster...";
			privateword = "Privat";
			privateroomName = "Privat Romnavn: ";
		}
		if (PlayerPrefs.GetInt("language") == 4)
		{
			mainmenu = "Menu głowne";
			connecting = "Dołączanie...";
			joinroom = "<size=8>Dolącz do pokoju</size>";
			noroomscreated = "Brak utworzonych pokoi...";
			createroom = "Stwórz pokój";
			playername = "Spillernavn: ";
			roomname = "Nazwa gracza: ";
			custardamount = "Ilość kremów: ";
			returntolobby = "Powrót do lobby";
			loading = "Wczytywanie...";
			privateword = "Prywatne";
			privateroomName = "Nazwa prywatnego pokoju: ";
		}
		if (PlayerPrefs.GetInt("language") == 5)
		{
			mainmenu = "Menu Principal";
			connecting = "Conectando...";
			joinroom = "<size=8>Entrar no Quarto</size>";
			noroomscreated = "Nenhuma sala criada...";
			createroom = "Criar Quarto";
			playername = "Nome do Jogador: ";
			roomname = "Nome  do Quarto: ";
			custardamount = "Quantidade de Custard: ";
			returntolobby = "Retornar ao Lobby";
			loading = "Carregando...";
			privateword = "Privado";
			privateroomName = "Nome do Servidor Privado: ";
		}
		if (PlayerPrefs.GetInt("language") == 6)
		{
			mainmenu = "เมน\u0e39หล\u0e31ก";
			connecting = "กำล\u0e31งเช\u0e37\u0e48อมต\u0e48อ...";
			joinroom = "<size=12>เข\u0e49าห\u0e49อง</size>";
			noroomscreated = "ไม\u0e48ม\u0e35ห\u0e49อง...";
			createroom = "สร\u0e49างห\u0e49อง";
			playername = "ช\u0e37\u0e48อผ\u0e39\u0e49เล\u0e48น: ";
			roomname = "ห\u0e49องช\u0e37\u0e48อ: ";
			custardamount = "จำนวนค\u0e31สตาร\u0e4cด: ";
			returntolobby = "กล\u0e31บไปย\u0e31งล\u0e47อบบ\u0e35\u0e49";
			loading = "กำล\u0e31งโหลด...";
			privateword = "ส\u0e48วนต\u0e31ว";
			privateroomName = "ช\u0e37\u0e48อห\u0e49องส\u0e48วนต\u0e31ว: ";
		}
		if (PlayerPrefs.GetInt("language") == 7)
		{
			mainmenu = "Ana Menü";
			connecting = "Bağlanıyor...";
			joinroom = "<size=11>Odaya Katıl</size>";
			noroomscreated = "Hiç bir oda yapılmamış...";
			createroom = "Oda Yarat";
			playername = "Oyuncu Adı: ";
			roomname = "Oda Adı: ";
			custardamount = "Muhallebi Sayısı: ";
			returntolobby = "Lobiye Dön";
			loading = "Yükleniyor...";
			privateword = "Özel";
			privateroomName = "Özel Oda Adı: ";
		}
	}

	private void Start()
	{
		PhotonNetwork.isMessageQueueRunning = true;
		PhotonNetwork.autoJoinLobby = true;
		PhotonNetwork.EnableLobbyStatistics = true;
		Screen.lockCursor = false;
		allRooms = PhotonNetwork.GetRoomList();
		newRoomName = "Room Name " + UnityEngine.Random.Range(111, 999);
		playerName = "Player " + UnityEngine.Random.Range(111, 999);
		maxPlayersOptions.Add(5);
		maxPlayersOptions.Add(10);
		maxPlayersOptions.Add(15);
		maxPlayersOptions.Add(20);
		maxPlayersOptions.Add(25);
		maxPlayers = maxPlayersOptions[2];
		selectedMap = 0;
		if (roundDuration == 0)
		{
			roundDuration = 600;
		}
		gameMode = "TDM";
		string fromFile=UsbOptions.Read().PlayerName;
        if(fromFile!="")playerName=fromFile;
        if (PlayerPrefs.HasKey("PlayerName") && PlayerPrefs.GetString("PlayerName").Trim()!="")
		{
			playerName = PlayerPrefs.GetString("PlayerName");
		}
		Cursor.visible = true;
		Screen.lockCursor = false;
	}

	float retry;
    const string RoomVersion="sl-ae-ps3-v2";
    string channel="SL1 AE / EU";
    bool leaving,loadingMap;
    const string Running="AEStarted";
    bool waiting,starting,returning;
    float deadline;
    string notice="";
    bool Spanish {get{return PlayerPrefs.GetInt("language")==1;}}
    string T(string es,string en){return Spanish?es:en;}
    void ResetRoom(){
        waiting=starting=returning=connectingToRoom=createRoom=false;
        fadeValue=0;deadline=0;
    }
    void ExitRoom(){
        if(loadingMap||returning||starting)return;
        if(!PhotonNetwork.inRoom){ResetRoom();return;}
        returning=true;deadline=Time.realtimeSinceStartup+12;
        if(!PhotonNetwork.LeaveRoom()){returning=false;notice=T("No se pudo salir.","Unable to leave.");}
    }
    static bool RunningNow(Room room){
        return room!=null&&object.Equals(room.customProperties[Running],true);
    }
    void RequestPlay(){
        var room=PhotonNetwork.room;
        if(!waiting||starting||returning||loadingMap||room==null||!PhotonNetwork.isMasterClient)return;
        if(object.Equals(room.customProperties["GameMode"],"DM")&&room.playerCount<2){
            notice=T("Versus necesita dos jugadores.","Versus requires two players.");return;
        }
        notice="";starting=true;deadline=Time.realtimeSinceStartup+10;
        var props=new ExitGames.Client.Photon.Hashtable();props[Running]=true;
        var expected=new ExitGames.Client.Photon.Hashtable();expected[Running]=false;
        // Wait for the authoritative room update before changing scenes.
        room.SetCustomProperties(props,expected);
        if(!PhotonNetwork.offlineMode)PhotonNetwork.SendOutgoingCommands();
    }
    void EnterMap(Room room){
        if(loadingMap||!waiting||returning||room==null||!RunningNow(room))return;
        loadingMap=true;starting=false;waiting=false;
        if(PhotonNetwork.isMasterClient&&!PhotonNetwork.offlineMode){
            room.open=false;room.visible=false;PhotonNetwork.SendOutgoingCommands();
        }
        StartCoroutine(LoadMap("MAP"));
    }
    void ShowWaiting(){
        var room=PhotonNetwork.room;if(room==null)return;
        bool host=PhotonNetwork.isMasterClient;
        AnniversaryPad.Begin(host?12:13);
        float w=Mathf.Min(Screen.width-40,620),h=Mathf.Min(Screen.height-40,404);
        float left=(Screen.width-w)/2,top=(Screen.height-h)/2;
        GUI.BeginGroup(new Rect(left,top,w,h));
        GUI.Box(new Rect(0,0,w,h),T("Sala de espera","Waiting room")+"   /   "+room.name,GUI.skin.window);
        GUI.Label(new Rect(23,39,w-46,32),room.customProperties["MapName"]+"   /   "+
            (object.Equals(room.customProperties["GameMode"],"DM")?deathmatch:teamdeathmatch)+"   /   "+room.playerCount+" / "+room.maxPlayers);
        var players=PhotonNetwork.playerList;
        for(int i=0;i<players.Length&&i<6;i++){
            var player=players[i];float y=76+i*29;
            GUI.Label(new Rect(25,y,w-210,29),player.name);
            if(player.isMasterClient)GUI.Label(new Rect(w-177,y,152,29),T("Anfitrion","Host"));
        }
        string msg=returning?T("Saliendo...","Leaving..."):starting?loading:notice!=""?notice:
            host?T("Pulsa Jugar para empezar.","Press Play to start."):T("Esperando al anfitrion.","Waiting for the host.");
        GUI.Label(new Rect(22,h-126,w-44,48),msg);
        GUI.enabled=!starting&&!returning;
        if(host&&AnniversaryPad.Button(new Rect(w-217,h-68,192,46),T("Jugar","Play")))RequestPlay();
        if(AnniversaryPad.Button(new Rect(23,h-68,170,46),T("Salir de la sala","Leave room")))ExitRoom();
        GUI.enabled=true;GUI.EndGroup();AnniversaryPad.End();
    }
    void ReturnToMenu(){
        if(leaving||loadingMap)return;
        leaving=true;PhotonNetwork.isMessageQueueRunning=true;
        if(PhotonNetwork.connectionState!=ConnectionState.Disconnected)PhotonNetwork.Disconnect();
        Application.LoadLevel("MENU");
    }
    private void Update(){
        if(leaving||loadingMap)return;
        if((returning||starting||connectingToRoom)&&Time.realtimeSinceStartup>deadline){
            if(returning||connectingToRoom){ReturnToMenu();return;}
            starting=false;notice=T("Sin respuesta. Vuelve a pulsar Jugar.","No response. Press Play again.");
        }
        if(waiting){
            if(returning)return;
            var room=PhotonNetwork.room;
            if(room==null){ResetRoom();return;}
            if(RunningNow(room)){EnterMap(room);return;}
            if(AnniversaryPad.Return)ExitRoom();
            return;
        }
        if(connectingToRoom){if(AnniversaryPad.Return)ReturnToMenu();return;}
        if(AnniversaryPad.Return){
            if(createRoom)createRoom=false;
            else ReturnToMenu();
            return;
        }
        if(!PhotonNetwork.connected && Time.realtimeSinceStartup>=retry && PhotonNetwork.connectionState==ConnectionState.Disconnected){
            retry=Time.realtimeSinceStartup+8;
            var cfg=UsbOptions.Read();
            channel=UsbOptions.Channel(RoomVersion,cfg.AppId);
            PhotonNetwork.ConnectToRegion(CloudRegionCode.eu,RoomVersion);
        }
        if(PhotonNetwork.insideLobby)allRooms=PhotonNetwork.GetRoomList();
    }

    private void OnGUI()
	{
		GUI.skin = guiSKin;
        if(waiting){ShowWaiting();return;}
        if(loadingMap||connectingToRoom){FadeScreen();return;}
        AnniversaryPad.Begin(createRoom?11:10);
		if (GUI.Button(new Rect(0f, 0f, 120f, 60f), mainmenu))
		{
			ReturnToMenu();
		}
		GUI.color = Color.white;
		GUI.depth = -2;
		if (!PhotonNetwork.insideLobby)
		{
			GUI.enabled = false;
		}
		else
		{
			GUI.enabled = true;
		}
		GUI.color = new Color(1f, 1f, 1f, 0.9f);
		GUI.color = Color.white;
		GUILayout.BeginArea(new Rect(Screen.width / 2 - 255, Screen.height / 2 - 185, 510f, 370f), createRoom?createroom:channel, GUI.skin.window);
		ShowConnectMenu();
		GUILayout.EndArea();
		if (!PhotonNetwork.insideLobby)
		{
			GUI.color = Color.white;
			GUI.Box(new Rect(Screen.width / 2 - 75, Screen.height / 2 - 15, 150f, 30f), connecting);
		}
		FadeScreen();
        GUI.enabled=true;
        if(notice!="")GUI.Label(new Rect(15,Screen.height-34,Screen.width-30,32),notice);
        else DS3Hints.Row(new Rect(15,Screen.height-38,Screen.width-30,34),T("Cross:Elegir|Dpad:Letra|Square:Borrar|Circle:Volver","Cross:Select|Dpad:Letter|Square:Delete|Circle:Back"));
        AnniversaryPad.End();
	}

	void Join(string roomName){
        if(string.IsNullOrEmpty(roomName)||roomName.Trim().Length==0)return;
        CheckPlayerNameAndRoom();PhotonNetwork.playerName=playerName;
        PlayerPrefs.SetString("PlayerName",playerName);notice="";
        deadline=Time.realtimeSinceStartup+18;
        connectingToRoom=PhotonNetwork.JoinRoom(roomName.Trim());
        if(!connectingToRoom)notice=T("No se pudo entrar.","Unable to join.");
    }

    private void ShowConnectMenu()
	{
		GUILayout.Space(10f);
		if (!createRoom)
		{
			scroll = GUILayout.BeginScrollView(scroll, GUILayout.Width(500f), GUILayout.Height(225f));
			if (allRooms != null && allRooms.Length > 0)
			{
				RoomInfo[] array = allRooms;
				foreach (RoomInfo roomInfo in array)
				{
					if (roomInfo!=null&&roomInfo.open&&roomInfo.visible)
					{
						GUILayout.BeginHorizontal("box");
						GUILayout.Label(roomInfo.name, GUILayout.Width(150f));
						GUILayout.Label(roomInfo.customProperties["MapName"] as string??"-", GUILayout.Width(135f));
						GUILayout.Label(roomInfo.playerCount + "/" + roomInfo.maxPlayers, GUILayout.Width(60f));
						GUILayout.FlexibleSpace();
						if (AnniversaryPad.Row(joinroom, GUILayout.Width(100f))&&!connectingToRoom&&PhotonNetwork.insideLobby)
						{
							Join(roomInfo.name);
						}
						GUILayout.EndHorizontal();
					}
				}
			}
			else
			{
				GUILayout.Label(noroomscreated);
			}
			GUILayout.EndScrollView();
			GUILayout.Space(5f);
			GUILayout.BeginHorizontal();
			GUILayout.Label(playername);
			playerName = AnniversaryPad.Field(playerName, 20, GUILayout.Height(25f));
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label(privateroomName);
			newRoomName = AnniversaryPad.Field(newRoomName, 25, GUILayout.Height(25f));
			if (AnniversaryPad.Row(joinroom, GUILayout.Width(100f))&&!connectingToRoom&&PhotonNetwork.insideLobby)
			{
				Join(newRoomName);
			}
			GUILayout.EndHorizontal();
			GUILayout.FlexibleSpace();
			GUILayout.BeginHorizontal();
			GUILayout.FlexibleSpace();
			if (AnniversaryPad.Row(createroom, GUILayout.Width(130f), GUILayout.Height(25f)))
			{
				createRoom = true;
				CheckPlayerNameAndRoom();
				PlayerPrefs.SetString("PlayerName", playerName);
			}
			GUILayout.EndHorizontal();
		}
		else
		{
			GUILayout.BeginHorizontal();
			GUILayout.Label(roomname, GUILayout.Width(130f));
			newRoomName = AnniversaryPad.Field(newRoomName, 25, GUILayout.Height(25f));
			GUILayout.EndHorizontal();
			GUILayout.Space(5f);
			GUILayout.BeginHorizontal();
			GUILayout.Label(custardamount, GUILayout.Width(130f));
			for (int j = 0; j < maxPlayersOptions.Count; j++)
			{
				if (maxPlayers == maxPlayersOptions[j])
				{
					GUI.color = Color.red;
				}
				else
				{
					GUI.color = Color.white;
				}
				if (AnniversaryPad.Row(maxPlayersOptions[j].ToString(), GUILayout.Width(30f), GUILayout.Height(25f)))
				{
					maxPlayers = maxPlayersOptions[j];
				}
			}
			GUI.color = Color.white;
			privatematch = AnniversaryPad.Toggle(privatematch, privateword);
			GUILayout.EndHorizontal();
			GUILayout.Space(5f);
			GUILayout.BeginHorizontal();
			GUILayout.Label("Game Mode: ", GUILayout.Width(130f));
			if (gameMode == "TDM")
			{
				GUI.color = Color.red;
			}
			if (AnniversaryPad.Row(teamdeathmatch, GUILayout.Width(140f), GUILayout.Height(25f)))
			{
				gameMode = "TDM";
			}
			GUI.color = Color.white;
			if (gameMode == "DM")
			{
				GUI.color = Color.red;
			}
			if (!hidedeathmatch && AnniversaryPad.Row(deathmatch, GUILayout.Width(140f), GUILayout.Height(25f)))
			{
				gameMode = "DM";
			}
			GUILayout.EndHorizontal();
			GUI.color = Color.white;
			GUILayout.Space(5f);
			GUILayout.BeginHorizontal();
			mapScroll = GUILayout.BeginScrollView(mapScroll, false, true, GUILayout.Width(240f), GUILayout.Height(160f));
			for (int k = 0; k < allMaps.Count; k++)
			{
				if (selectedMap == k)
				{
					GUI.color = Color.red;
				}
				else
				{
					GUI.color = Color.white;
				}
				if (AnniversaryPad.Row(allMaps[k].mapName, GUILayout.Height(47f)))
				{
					selectedMap = k;
				}
			}
			GUI.color = Color.white;
			GUILayout.EndScrollView();
			GUILayout.Space(10f);
			if (allMaps[selectedMap].mapPreview != null)
			{
				GUILayout.Label(allMaps[selectedMap].mapPreview, GUILayout.Width(230f), GUILayout.Height(160f));
			}
			GUILayout.EndHorizontal();
			GUILayout.FlexibleSpace();
			GUILayout.BeginHorizontal();
			if (AnniversaryPad.Row(returntolobby, GUILayout.Width(160f), GUILayout.Height(25f)))
			{
				createRoom = false;
			}
			GUILayout.FlexibleSpace();
			if (AnniversaryPad.Row(createroom,GUILayout.Width(174f),GUILayout.Height(25f))&&!connectingToRoom&&PhotonNetwork.insideLobby&&allMaps.Count>0)
			{
				CheckPlayerNameAndRoom();
				PhotonNetwork.player.name = playerName;
				ExitGames.Client.Photon.Hashtable hashtable = new ExitGames.Client.Photon.Hashtable();
				PlayerPrefs.SetInt("mapID", selectedMap);
				hashtable["MapName"] = allMaps[selectedMap].mapName;
				hashtable["GameMode"] = gameMode;
                hashtable["MapIndex"] = selectedMap;
                hashtable[Running]=false;
                hashtable["Custards"] = maxPlayers;
				string[] customRoomPropertiesForLobby = new string[2] { "MapName", "GameMode" };
				RoomOptions roomOptions = new RoomOptions();
				TypedLobby typedLobby = new TypedLobby();
				roomOptions.maxPlayers = 6; // The numeric selector above controls custards.
				roomOptions.isOpen = true;
				roomOptions.isVisible = !privatematch;
				roomOptions.customRoomProperties = hashtable;
				roomOptions.customRoomPropertiesForLobby = customRoomPropertiesForLobby;
				PlayerPrefs.SetString("gamemode", gameMode);
				PlayerPrefs.SetInt("custardamount", maxPlayers);
				
				notice="";deadline=Time.realtimeSinceStartup+18;
                connectingToRoom=PhotonNetwork.CreateRoom(newRoomName.Trim(),roomOptions,typedLobby);
                if(!connectingToRoom)notice=T("No se pudo crear la sala.","Unable to create room.");
			}
			GUILayout.EndHorizontal();
		}
		playerName = playerName.Replace(">", string.Empty);
		newRoomName = newRoomName.Replace(">", string.Empty);
	}

	private void FadeScreen()
	{
		if (connectingToRoom)
		{
			fadeDir = 1;
			fadeValue += (float)(fadeDir * 15) * Time.deltaTime;
			fadeValue = Mathf.Clamp01(fadeValue);
			GUI.color = new Color(1f, 1f, 1f, fadeValue);
			GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), blackScreen);
			GUI.color = Color.white;
			GUI.Label(new Rect(Screen.width / 2 - 75, Screen.height / 2 - 15, 150f, 30f), loading);
		}
	}

	private IEnumerator LoadMap(string sceneName)
	{
		connectingToRoom = true;
		PhotonNetwork.isMessageQueueRunning = false;
		fadeDir = 1;
		yield return new WaitForSeconds(.3f);
		Application.backgroundLoadingPriority = ThreadPriority.Normal;
		yield return Application.LoadLevelAsync(sceneName);
		Debug.Log("Loading complete");
	}

	private void CheckPlayerNameAndRoom()
	{
		string text = playerName.Replace(" ", string.Empty);
		if (text == string.Empty)
		{
			playerName = "Player " + UnityEngine.Random.Range(111, 999);
		}
		string text2 = newRoomName.Replace(" ", string.Empty);
		if (text2 == string.Empty)
		{
			newRoomName = "Room Name " + UnityEngine.Random.Range(111, 999);
		}
	}

	private void OnJoinedRoom()
	{
		if(loadingMap||leaving||waiting)return;
        ResetRoom();waiting=true;notice="";
        if(PhotonNetwork.room!=null){
            var props=PhotonNetwork.room.customProperties;
            object map=props["MapIndex"],count=props["Custards"];
            string mode=props["GameMode"] as string;
            if(map is int&&(int)map>=0&&(int)map<allMaps.Count)PlayerPrefs.SetInt("mapID",(int)map);
            if(count is int&&(int)count>=5&&(int)count<=25)PlayerPrefs.SetInt("custardamount",(int)count);
            if(mode=="DM"||mode=="TDM")PlayerPrefs.SetString("gamemode",mode);
        }
        Debug.Log("AE waiting room");
    }

    	private void OnJoinedLobby()
	{
		notice="";
	}

	private void OnLeftRoom()
	{
        ResetRoom();notice="";
	}

	private void OnPhotonJoinRoomFailed()
	{
		notice=T("Sala no disponible.","Room unavailable.");fadeValue=0;
		connectingToRoom = false;
	}

	private void OnPhotonCreateRoomFailed()
	{
		notice=T("No se pudo crear la sala. Prueba otro nombre.","Unable to create. Try another name.");fadeValue=0;
		connectingToRoom = false;
	}

	private void OnPhotonPlayerConnected()
	{
		UnityEngine.MonoBehaviour.print("Player connected");
	}

	private void OnDisconnectedFromPhoton()
	{
		ResetRoom();
        if(!leaving&&!loadingMap){notice=T("Conexion perdida. Reintentando...","Disconnected. Retrying...");retry=Time.realtimeSinceStartup+4;}
	}
}



