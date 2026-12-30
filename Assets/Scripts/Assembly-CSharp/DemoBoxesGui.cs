using UnityEngine;

public class DemoBoxesGui : MonoBehaviour
{
	public bool HideUI;

	private void OnGUI()
	{
		if (HideUI)
		{
			return;
		}
		GUILayout.Label(PhotonNetwork.connectionStateDetailed.ToString());
		if (!PhotonNetwork.connected)
		{
			if (PadPointer.LayoutButton("Connect"))
			{
				PhotonNetwork.ConnectUsingSettings(null);
			}
		}
		else if (PadPointer.LayoutButton("Disconnect"))
		{
			PhotonNetwork.Disconnect();
		}
	}
}
