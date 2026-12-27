using System.Collections;
using Photon;
using UnityEngine;

public class Mechanics : Photon.MonoBehaviour
{
	public GameObject[] custardpos;

	public Transform custard;

	public bool showobjective;

	public Transform startpoint;

	public bool gamestart;

	public Transform NPC1;

	public Transform NPC2;

	public Transform versuspoint;

	public GameObject myplayer;

	public GameObject mymonster;

	public Transform presetCustards;

	public int maxcustards = 10;

	public int custardsleft;

	public string npcplayer = "playerTank";

	private string objective;

	public bool isversus;

	public bool atbeginning;

	public GameManager gm;

	public int mapID;

	private void Awake()
	{
		if (!PhotonNetwork.offlineMode)
		{
			presetCustards.gameObject.SetActive(false);
		}
		else
		{
			PlayerPrefs.SetInt("custardamount", 10);
			custardsleft = 10;
		}
		gm = GetComponent<GameManager>();
		if (base.photonView.isMine)
		{
			maxcustards = PlayerPrefs.GetInt("custardamount");
			atbeginning = true;
		}
		else if (!PhotonNetwork.offlineMode)
		{
			maxcustards = GameObject.FindGameObjectsWithTag("custard").Length;
		}
		else
		{
			maxcustards = 10;
		}
		if (PhotonNetwork.isMasterClient)
		{
			mapID = PlayerPrefs.GetInt("mapID");
			base.photonView.RPC("setMap", PhotonTargets.AllBuffered, mapID);
			if (PlayerPrefs.GetString("gamemode") == "DM")
			{
				mymonster = PhotonNetwork.Instantiate(npcplayer, versuspoint.position, versuspoint.rotation, 0, null);
				base.photonView.RPC("IsVersus", PhotonTargets.AllBuffered);
			}
			else
			{
				SpawnSurvivor();
				PhotonNetwork.Instantiate("TinkyWinkyNPC", versuspoint.position, versuspoint.rotation, 0, null);
			}
		}
		else
		{
			SpawnSurvivor();
			
		}
	}

	public static float protectedUntil;
    public void SpawnSurvivor(){
        if(myplayer || mymonster || !startpoint)return;
        Vector3 home=startpoint.position, pos=home;
        int n=Mathf.Max(0,PhotonNetwork.player.ID-1);
        for(int i=0;i<24;i++){
            int k=(i+n)%24;
            Vector3 p=home+Quaternion.Euler(0,60*(k%6),0)*Vector3.forward*(k==0?0:2.4f*(1+k/6));
            RaycastHit hit;
            if(!Physics.Raycast(p+Vector3.up*3,Vector3.down,out hit,10,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)||hit.normal.y<.56f)continue;
            p.y=hit.point.y+Mathf.Max(.22f,Mathf.Min(1.05f,home.y-hit.point.y));
            if(Physics.CheckCapsule(hit.point+Vector3.up*.48f,hit.point+Vector3.up*1.52f,.37f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))continue;
            bool clear=true;foreach(var x in FindObjectsOfType<PlayerHandler>())if((x.transform.position-p).sqrMagnitude<3f)clear=false;
            if(clear){pos=p;break;}
        }
        myplayer=PhotonNetwork.Instantiate("player",pos,startpoint.rotation,0,null);
        protectedUntil=Time.realtimeSinceStartup+3;
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-batchmode")<0){Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
    }
    private void Update()
	{
		if (ConsolePad.Blocked)
		{
			return;
		}
		if (PhotonNetwork.isMasterClient && isversus && mymonster == null)
		{
			if(myplayer)PhotonNetwork.Destroy(myplayer.gameObject);
			mymonster = PhotonNetwork.Instantiate(npcplayer, versuspoint.position, versuspoint.rotation, 0, null);
		}
		if (base.photonView.isMine && atbeginning)
		{
			if (custardsleft < maxcustards)
			{
				custardpos = GameObject.FindGameObjectsWithTag("custardPOS");
				GameObject[] array = custardpos;
				foreach (GameObject gameObject in array)
				{
					if (custardsleft < maxcustards)
					{
						int num = Random.Range(1, 3);
						if (num == 1)
						{
							PhotonNetwork.InstantiateSceneObject("custard", gameObject.transform.position, gameObject.transform.rotation, 0, null);
							gameObject.transform.tag = "Untagged";
							custardsleft++;
						}
					}
				}
			}
			if (custardsleft == maxcustards && !showobjective)
			{
				StartCoroutine(ShowObjectiveNow());
			}
		}
		else if (!showobjective)
		{
			maxcustards = GameObject.FindGameObjectsWithTag("custard").Length;
			StartCoroutine(ShowObjectiveNow());
		}
		if (gamestart && maxcustards>0 && GameObject.FindGameObjectsWithTag("custard").Length == 0)
		{
			PhotonNetwork.LeaveRoom();
			Application.LoadLevel("Win");
		}
	}

	private IEnumerator ShowObjectiveNow()
	{
		showobjective = true;
		objective = "Collect All " + maxcustards + " Custards";
		if (PlayerPrefs.GetInt("language") == 1)
		{
			objective = "Recoge las " + maxcustards + " tubipapillas";
		}
		if (PlayerPrefs.GetInt("language") == 2)
		{
			objective = "Verzamel Alle " + maxcustards + " Custards";
		}
		if (PlayerPrefs.GetInt("language") == 3)
		{
			objective = "Samle " + maxcustards + " Kaker";
		}
		if (PlayerPrefs.GetInt("language") == 4)
		{
			objective = "Zbierz wszystkie " + maxcustards + " kremy";
		}
		if (PlayerPrefs.GetInt("language") == 5)
		{
			objective = "Colete Todas as " + maxcustards + " Custards";
		}
		if (PlayerPrefs.GetInt("language") == 6)
		{
			objective = "เก\u0e47บค\u0e31สตาร\u0e4cดท\u0e31\u0e49ง " + maxcustards + " ช\u0e34\u0e49น";
		}
		if (PlayerPrefs.GetInt("language") == 7)
		{
			objective = " " + maxcustards + " Tane Muhallebi Topla";
		}
		base.gameObject.GetComponent<GUIText>().text = objective;
		base.gameObject.GetComponent<GUIText>().enabled = true;
		yield return new WaitForSeconds(5f);
		base.gameObject.GetComponent<GUIText>().enabled = false;
		gamestart = true;
	}

	[PunRPC]
	private void IsVersus()
	{
		isversus = true;
	}

	[PunRPC]
	private void setMap(int mapID2)
	{
		if (base.photonView.isMine)
		{
			mapID2 = mapID;
		}
		mapID = mapID2;
	}
}
