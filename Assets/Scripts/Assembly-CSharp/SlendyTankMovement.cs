using System.Collections;
using Photon;
using UnityEngine;

public class SlendyTankMovement : Photon.MonoBehaviour
{
	public bool isskintubby;

	public Transform target;

	public UnityEngine.NavMeshAgent agent;

	public float walkspeed = 6f;

	public float runspeed = 12f;

	public Transform model;

	public bool chase;

	public bool attack;

	private bool isattacking;

	private Vector3 oldpos;

	private void Awake()
	{
		agent = GetComponent<UnityEngine.NavMeshAgent>();
		oldpos = base.transform.position;
	}

	private void Start()
	{
		if (PhotonNetwork.isMasterClient && GameObject.Find("Mechanics").GetComponent<Mechanics>().isversus)
		{
			base.photonView.RPC("DestoryNPC", PhotonTargets.AllBuffered);
		}
	}

	private void Update()
	{
		if(!GetComponent<FindPlayers>() || !GetComponent<FindPlayers>().target)return;
        int num = GameObject.FindGameObjectsWithTag("custard").Length;
		if (num == 10)
		{
			runspeed = 8f;
		}
		if (num == 4)
		{
			runspeed = 10f;
		}
		if (num == 2)
		{
			runspeed = 12f;
		}
		if (oldpos != base.transform.position)
		{
			if (chase)
			{
				if (!attack)
				{
					if (!isskintubby)
					{
					}
					agent.speed = runspeed;
				}
			}
			else if (!attack)
			{
				if (!isskintubby)
				{
				}
				agent.speed = walkspeed;
			}
		}
		else if (!attack && isskintubby)
		{
		}
		if (chase)
		{
			if (!attack)
			{
				target = base.gameObject.GetComponent<FindPlayers>().target.transform;
				if (base.photonView.isMine)
				{
					agent.SetDestination(target.position);
				}
			}
		}
		else
		{
			target = base.gameObject.GetComponent<FindPlayers>().target.transform;
			if (base.photonView.isMine)
			{
				agent.SetDestination(target.gameObject.GetComponent<NearestCustard>().target.transform.position);
			}
		}
		if (attack && !isattacking)
		{
			StartCoroutine(AttackNow());
		}
		if (base.photonView.isMine)
		{
			GetComponent<UnityEngine.NavMeshAgent>().enabled = true;
		}
		else
		{
			GetComponent<UnityEngine.NavMeshAgent>().enabled = false;
		}
		oldpos = base.transform.position;
	}

	private IEnumerator AttackNow()
	{
		base.transform.LookAt(target.position);
		isattacking = true;
		agent.enabled = false;
		yield return new WaitForSeconds(2f);
		attack = false;
		isattacking = false;
		agent.enabled = true;
	}

	[PunRPC]
	private void DestoryNPC()
	{
		Object.Destroy(base.gameObject);
	}
}


