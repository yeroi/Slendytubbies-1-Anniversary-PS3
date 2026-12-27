using UnityEngine;

public class KillPlayer : MonoBehaviour
{
	public Transform deathobj;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
		if (Time.realtimeSinceStartup>=Mechanics.protectedUntil && other.CompareTag("Player") && other.GetComponent<PhotonView>() && other.GetComponent<PhotonView>().isMine)
		{
			Mechanics.protectedUntil=Time.realtimeSinceStartup+1;
            PhotonNetwork.Destroy(other.gameObject);
			Object.Instantiate(deathobj, new Vector3(0.5f, 0.75f, 2f), base.transform.rotation);
		}
	}
}
