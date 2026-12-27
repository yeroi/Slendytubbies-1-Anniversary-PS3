using System.Collections;
using ExitGames.Client.Photon;
using Photon;
using UnityEngine;

public class ToggleMode : Photon.MonoBehaviour
{
	public Transform NEW;

	public Transform OLD;

	public bool isMenu;

	public bool disableFog;

	public Material[] skyboxes;

	public Color[] fogcolor;

	public Color[] suncolor;

	private int mapID;
    Light sun;

	public GUISkin guiSkin;

	public bool isClassic;

	private void Awake()
	{
	}

	private IEnumerator Start()
	{
		if (Application.loadedLevelName == "MAP")
		{
			base.transform.localPosition = new Vector3(0f, 0.9f, 0f);
		}
		yield return null;
		var maps=GameObject.Find("<MAPS>");
        if(maps){ NEW=maps.transform.Find("NEW");OLD=maps.transform.Find("OLD"); }
        if(!NEW||!OLD){enabled=false;yield break;}
        if(isMenu){
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight=new Color(.20f,.24f,.28f);
            RenderSettings.fogColor=new Color(.046f,.064f,.085f);
        }
		if (!isMenu)
		{
			mapID = GameObject.Find("Mechanics").GetComponent<Mechanics>().mapID;
			if (!PhotonNetwork.offlineMode&&PhotonNetwork.room!=null)
			{
				ExitGames.Client.Photon.Hashtable cp = PhotonNetwork.room.customProperties;
				if ((cp["MapName"] as string) == "Day")
				{
					mapID = 0;
				}
				if ((cp["MapName"] as string) == "Dusk")
				{
					mapID = 1;
				}
				if ((cp["MapName"] as string) == "Night")
				{
					mapID = 2;
				}
			}
		}
		mapID=Mathf.Clamp(mapID,0,2);
        var key=GameObject.Find("Directional Light");
        if(key)sun=key.GetComponent<Light>();
        #if UNITY_PS3 && !UNITY_EDITOR
        if(!isMenu && !disableFog && GetComponent<Camera>().enabled && !GetComponent<SL1Mist>()) gameObject.AddComponent<SL1Mist>();
        #endif
        if (PlayerPrefs.GetInt("GraphicMode") == 0)
		{
			ToHD();
		}
		else
		{
			isClassic = true;
			ToClassic();
		}
		yield return null;
	}

	private void Update()
	{
		if (ConsolePad.ChangeView&&NEW&&OLD)
		{
			if (NEW.gameObject.activeSelf)
			{
				ToClassic();
			}
			else
			{
				ToHD();
			}
		}
		RenderSettings.fog = !disableFog;
		if (!isMenu && sun)
		{
			sun.color = suncolor[mapID];
		}
	}

	private void ToHD()
	{
		NEW.gameObject.SetActive(true);
		OLD.gameObject.SetActive(false);
		GetComponent<Camera>().clearFlags = CameraClearFlags.Skybox;
		if (!isMenu)
		{
			RenderSettings.fogDensity = 0.045f;
			RenderSettings.fogColor = fogcolor[mapID];
			RenderSettings.skybox = skyboxes[mapID];
            if(!RenderSettings.skybox&&mapID==0)RenderSettings.skybox=Resources.Load<Material>("DaySky");
		}
		GetComponent<Camera>().clearFlags = CameraClearFlags.Skybox;
		GetComponent<Camera>().backgroundColor = RenderSettings.fogColor;
		PlayerPrefs.SetInt("GraphicMode", 0);
		if ((mapID == 0 || mapID == 1) && base.transform.Find("Spotlight") != null)
		{
			base.transform.Find("Spotlight").gameObject.SetActive(true);
		}
	}

	private void ToClassic()
	{
		OLD.gameObject.SetActive(true);
		NEW.gameObject.SetActive(false);
		if (!isMenu)
		{
			RenderSettings.fogDensity = 0.045f;
			RenderSettings.fogColor = fogcolor[mapID];
			RenderSettings.skybox = skyboxes[mapID];
            if(!RenderSettings.skybox&&mapID==0)RenderSettings.skybox=Resources.Load<Material>("DaySky");
		}
		GetComponent<Camera>().clearFlags = CameraClearFlags.Color;
		GetComponent<Camera>().backgroundColor = RenderSettings.fogColor;
		PlayerPrefs.SetInt("GraphicMode", 1);
		if ((mapID == 0 || mapID == 1) && base.transform.Find("Spotlight") != null)
		{
			base.transform.Find("Spotlight").gameObject.SetActive(true);
		}
	}
}

