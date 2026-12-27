using UnityEngine;

public class YouAreDead : MonoBehaviour
{
	public string dead = "You Have Been Caught";

	public string mainmenu = "Main Menu";

	public GUISkin guiSkin;

	private void Awake()
	{
		if (PlayerPrefs.GetInt("language") == 1)
		{
			dead = "Has Sido Atrapado";
			mainmenu = "Menu Principal";
		}
		GetComponent<GUIText>().text = dead;
	}

	bool done;
    void OnGUI(){
        if(done||ConsolePad.Blocked)return;
        Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
        var m=FindObjectOfType<Mechanics>();
        AnniversaryPad.Begin(19);
        int x=Screen.width/2-150,y=Screen.height/2;
        if(m && !m.myplayer && !m.mymonster && AnniversaryPad.Button(new Rect(x,y,300,48),PlayerPrefs.GetInt("language")==1?"Revivir":"Respawn")){
            m.SpawnSurvivor();
            if(m.myplayer){done=true;Destroy(gameObject);}
        }
        if(!done && AnniversaryPad.Button(new Rect(x,y+58,300,48),mainmenu)){
            done=true;PhotonNetwork.LeaveRoom();Application.LoadLevel("MENU");
        }
        AnniversaryPad.End();
    }
}
