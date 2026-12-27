using Photon;
using UnityEngine;

public class PlayerName : Photon.MonoBehaviour
{
	public string playerName = "Player";

	private void Start()
	{
		if (base.photonView.isMine)
		{
			base.enabled = false;
		}
		else
		{
			playerName = GetComponent<PhotonView>().owner.name;
		}
	}

	private void OnGUI()
	{
		GUI.depth = 2;
		GUI.skin.label.alignment = TextAnchor.LowerCenter;
		if (Application.isMobilePlatform)
		{
			GUI.skin.label.fontSize = (Screen.width + Screen.height * 2) / 90;
		}
		GUI.color = Color.green;
		float num = 0f;
		if ((bool)Camera.main)
		{
			Vector3 vector = Camera.main.WorldToScreenPoint(base.transform.position);
			if (vector.z * 3f < 50f)
			{
				num = vector.z * 3f;
			}
			else
			{
				num = 50f;
			}
			if (vector.z > 0f)
			{
				GUI.Label(new Rect(vector.x - 150f, (float)Screen.height - vector.y - 200f, 300f, 140f), "<b>" + playerName + "</b>");
			}
		}
	}
}
