using ExitGames.Client.Photon;
using Photon;
using UnityEngine;

public class LoadMapOffline : Photon.MonoBehaviour
{
	private void Start()
	{
		PhotonNetwork.offlineMode = true;
		Hashtable hashtable = new Hashtable();
		hashtable["MapName"] = CryptoPlayerPrefs.GetString("Map");
		hashtable["RoundDuration"] = "10";
		hashtable["GameMode"] = "TDM";
		PlayerPrefs.SetString("gamemode", "TDM");
		string[] array = new string[3] { "MapName", "RoundDuration", "GameMode" };
		RoomOptions roomOptions = new RoomOptions();
		TypedLobby typedLobby = new TypedLobby();
		PhotonNetwork.CreateRoom("Offline", roomOptions, typedLobby);
	}

	public void OnCreatedRoom()
	{
		Debug.Log("OnCreatedRoom");
		PhotonNetwork.LoadLevel("MAP");
	}
}
