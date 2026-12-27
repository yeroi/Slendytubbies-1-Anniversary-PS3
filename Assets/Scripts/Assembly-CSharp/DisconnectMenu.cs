using UnityEngine;

public class DisconnectMenu : MonoBehaviour
{
	private void Start()
	{
		if (PhotonNetwork.connected)
		{
			PhotonNetwork.Disconnect();
		}
	}
}
