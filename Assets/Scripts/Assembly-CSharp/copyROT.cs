using UnityEngine;

public class copyROT : MonoBehaviour
{
	public Transform toCopy;

	private void LateUpdate()
	{
		float x = toCopy.localEulerAngles.x;
		base.transform.localEulerAngles = new Vector3(0f, 0f, x - x * 2f);
		base.transform.localPosition = new Vector3(-0.18f, 0f, 0f);
	}
}
