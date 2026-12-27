using Photon;
using UnityEngine;

public class GameManager : Photon.MonoBehaviour
{
	public Transform playerPrefab;

	bool leaving;
    void ExitMatch(){
        if(leaving)return;
        leaving=true;Pause(false);
        PhotonNetwork.isMessageQueueRunning=true;
        if(PhotonNetwork.connected)PhotonNetwork.Disconnect();
        Application.LoadLevel("MENU");
    }
    public void Awake()
    {
        ConsolePad.Blocked=false;Time.timeScale=1;
		if (!PhotonNetwork.connected)
		{
			Application.LoadLevel(2);
		}
		else
		{
			PhotonNetwork.isMessageQueueRunning = true;
		}
	}

	private void Update(){
        if(leaving)return;
        if(ConsolePad.Start || Input.GetKeyDown(KeyCode.Escape))Pause(!ConsolePad.Blocked);
        else if(ConsolePad.Blocked && ConsolePad.Back)Pause(false);
    }
    void Pause(bool show){
        ConsolePad.Blocked=show; Cursor.visible=show; Cursor.lockState=show?CursorLockMode.None:CursorLockMode.Locked;
        if(PhotonNetwork.offlineMode)Time.timeScale=show?0:1;
    }
    void OnDestroy(){ConsolePad.Blocked=false;Time.timeScale=1;}
    static void RectBox(float x,float y,float w,float h,Color c){GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;}
    void OnGUI(){
        if(!ConsolePad.Blocked)return;
        AnniversaryPad.Begin(7);
        bool es=PlayerPrefs.GetInt("language")==1;
        var matrix=GUI.matrix;var old=GUI.color;GUI.depth=-500;
        RectBox(0,0,Screen.width,Screen.height,new Color(0,0,0,.68f));
        float z=Mathf.Min(Screen.width/960f,Screen.height/540f);
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-z*960)/2,(Screen.height-z*540)/2,0),Quaternion.identity,Vector3.one*z);
        RectBox(68,45,824,450,new Color(.07f,.07f,.07f,.98f));
        RectBox(100,119,756,2,new Color(.38f,.38f,.38f));
        RectBox(480,146,376,269,new Color(.025f,.025f,.025f));
        var title=new GUIStyle(GUI.skin.label);title.fontSize=26;title.fontStyle=FontStyle.Bold;
        title.normal.textColor=Color.white;title.richText=false;
        GUI.Label(new Rect(100,70,740,42),es?"PAUSA":"PAUSE",title);
        title.fontSize=18;
        GUI.Label(new Rect(504,162,326,31),(es?"JUGADORES   ":"PLAYERS   ")+PhotonNetwork.playerList.Length,title);
        title.fontStyle=FontStyle.Normal;
        int i=0;
        foreach(PhotonPlayer p in PhotonNetwork.playerList){
            if(i>=6)break;
            GUI.Label(new Rect(504,205+31*i++,330,29),(p.isMasterClient?"* ":"")+p.name+(p==PhotonNetwork.player?(es?"  (Tú)":"  (You)"):""),title);
        }
        if(AnniversaryPad.Button(new Rect(102,171,345,54),es?"Continuar":"Resume"))Pause(false);
        if(AnniversaryPad.Button(new Rect(102,238,345,54),es?"Salir al menú":"Main menu"))ExitMatch();
        DS3Hints.Row(new Rect(102,445,720,32),es?"Cross:Aceptar|Circle:Volver / Esc":"Cross:Select|Circle:Back / Esc",17,title.font,false);
        GUI.matrix=matrix;GUI.color=old;
        AnniversaryPad.End();
    }
    public void OnLeftRoom(){ }
    public void OnMasterClientSwitched(PhotonPlayer player)
	{
		Debug.Log("OnMasterClientSwitched: " + player);
		if (PhotonNetwork.connected)
		{
			base.photonView.RPC("SendChatMessage", PhotonNetwork.masterClient, "YOU ARE THE NEW HOST From:" + PhotonNetwork.player);
		}
	}

	public void OnDisconnectedFromPhoton()
	{
		Debug.Log("OnDisconnectedFromPhoton");
		if(!leaving)ExitMatch();
	}

	public void OnPhotonPlayerConnected(PhotonPlayer player)
	{
		Debug.Log("OnPhotonPlayerConnected: " + player);
	}

	public void OnPhotonPlayerDisconnected(PhotonPlayer player)
	{
		Debug.Log("OnPlayerDisconneced: " + player);
	}

	public void OnReceivedRoomList()
	{
		Debug.Log("OnReceivedRoomList");
	}

	public void OnReceivedRoomListUpdate()
	{
		Debug.Log("OnReceivedRoomListUpdate");
	}

	public void OnConnectedToPhoton()
	{
		Debug.Log("OnConnectedToPhoton");
	}

	public void OnFailedToConnectToPhoton()
	{
		Debug.Log("OnFailedToConnectToPhoton");
	}

	public void OnPhotonInstantiate(PhotonMessageInfo info)
	{
		Debug.Log("OnPhotonInstantiate " + info.sender);
	}
}

