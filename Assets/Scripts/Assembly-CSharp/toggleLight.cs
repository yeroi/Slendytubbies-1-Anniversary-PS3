using UnityEngine;

public class toggleLight : MonoBehaviour
{
	Light beam;
    PhotonView owner;
    void Awake(){
        beam=GetComponent<Light>();owner=GetComponentInParent<PhotonView>();
        if(beam&&beam.type==LightType.Spot){
            beam.spotAngle=Mathf.Clamp(beam.spotAngle,38f,55f);
            beam.intensity=Mathf.Clamp(beam.intensity,.8f,1.35f);
        }
    }
    private void Update()
    {
        if(!beam||ConsolePad.Blocked||(owner&&!owner.isMine))return;
		if (ConsolePad.Flash||Input.GetKeyDown(KeyCode.F))
		{
			beam.enabled=!beam.enabled;
		}
	}
}

