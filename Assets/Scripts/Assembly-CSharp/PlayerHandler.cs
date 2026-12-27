using System.Collections.Generic;
using Photon;
using UnityEngine;

public class PlayerHandler : Photon.MonoBehaviour
{
	public List<GameObject> remoteObjectsToDeactivate;

	public List<UnityEngine.MonoBehaviour> remoteScriptsToDeactivate;

	public List<GameObject> localObjectsToDeactivate;

	public List<UnityEngine.MonoBehaviour> localScriptsToDeactivate;

	public int isCrouching;

	public int yRot;

	public Transform hdModel;

	public Transform lowmodel;

	public Animation theModel;

	public bool isNPC;

	private Transform theCAM;

	private Vector3 oldPos;

	private Vector3 newPos;
    float walkingUntil;

	private Vector3 correctPlayerPos = new Vector3(0f, -100f, 0f);

	private Quaternion correctPlayerRot = Quaternion.identity;

	private void Awake()
	{
		theCAM = base.transform.Find("CAM");correctPlayerPos=oldPos=transform.position;correctPlayerRot=transform.rotation;
	}

	private void Start()
	{
		if (!base.photonView.isMine)
		{
			for (int i = 0; i < remoteObjectsToDeactivate.Count; i++)
			{
				Object.Destroy(remoteObjectsToDeactivate[i]);
			}
			for (int j = 0; j < remoteScriptsToDeactivate.Count; j++)
			{
				remoteScriptsToDeactivate[j].enabled = false;
			}
			if (isNPC && base.gameObject.name != "tinkyPlayer(Clone)")
			{
				GetComponent<CharacterController>().enabled = false;
			}
		}
		else
		{
			for (int k = 0; k < localObjectsToDeactivate.Count; k++)
			{
				localObjectsToDeactivate[k].active = false;
			}
			for (int l = 0; l < localScriptsToDeactivate.Count; l++)
			{
				Object.Destroy(localScriptsToDeactivate[l]);
			}
		}
	}

	private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (stream.isWriting)
		{
			stream.SendNext(base.transform.position);
			stream.SendNext(base.transform.rotation);
			stream.SendNext(isCrouching);
			stream.SendNext(yRot);
		}
		else
		{
			correctPlayerPos = (Vector3)stream.ReceiveNext();
			correctPlayerRot = (Quaternion)stream.ReceiveNext();
			isCrouching = (int)stream.ReceiveNext();
			yRot = (int)stream.ReceiveNext();
		}
	}

	private void Update()
	{
		if (PlayerPrefs.GetInt("GraphicMode") == 0)
		{
			if (lowmodel.gameObject.activeSelf)
			{
				lowmodel.gameObject.SetActive(false);
			}
			if (!hdModel.gameObject.activeSelf)
			{
				hdModel.gameObject.SetActive(true);
			}
			theModel = hdModel.GetComponent<Animation>();
		}
		else
		{
			if (hdModel.gameObject.activeSelf)
			{
				hdModel.gameObject.SetActive(false);
			}
			if (!lowmodel.gameObject.activeSelf)
			{
				lowmodel.gameObject.SetActive(true);
			}
			theModel = lowmodel.GetComponent<Animation>();
		}
		if (isCrouching == 1)
		{
			theModel.transform.localScale = new Vector3(2.5f, 1.25f, 2.5f);
		}
		else
		{
			theModel.transform.localScale = new Vector3(2.5f, 2.5f, 2.5f);
		}
		if (!base.photonView.isMine)
		{
			base.transform.position = Vector3.Lerp(base.transform.position, correctPlayerPos, Time.deltaTime * 8f);
			base.transform.rotation = Quaternion.Lerp(base.transform.rotation, correctPlayerRot, Time.deltaTime * 8f);
		}
		else
		{
			if (Input.GetKeyDown(KeyCode.LeftControl)||Input.GetKeyDown(KeyCode.Joystick1Button1))
			{
				isCrouching = 1;
				theCAM.localPosition = new Vector3(0f, 0.4f, 0f);
			}
			if (Input.GetKeyUp(KeyCode.LeftControl)||Input.GetKeyUp(KeyCode.Joystick1Button1))
			{
				isCrouching = 0;
				theCAM.localPosition = new Vector3(0f, 0.9f, 0f);
			}
		}
		if (isNPC)
		{
			return;
		}
		newPos=transform.position;
        Vector3 delta=newPos-oldPos;delta.y=0;oldPos=newPos;
        if(delta.sqrMagnitude>.0225f*Time.deltaTime*Time.deltaTime && delta.sqrMagnitude<4f)walkingUntil=Time.time+.075f;
        if(Time.time<walkingUntil){
            if(!theModel.IsPlaying("walking"))theModel.Play("walking");
        }else if(theModel.IsPlaying("walking")){
            theModel.Rewind("walking");theModel.Sample();theModel.Stop("walking");
        }
    }

    private void LateUpdate()
	{
		if (isNPC)
		{
			return;
		}
		if (base.photonView.isMine)
		{
			if (!isNPC)
			{
				yRot = (int)theModel.transform.Find("Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Spine2/Bip001 Spine3/Bip001 Neck").localEulerAngles.z;
			}
		}
		else if (!isNPC)
		{
			theModel.transform.Find("Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Spine2/Bip001 Spine3/Bip001 Neck").localEulerAngles = new Vector3(0f, 0f, yRot);
		}
	}
}
