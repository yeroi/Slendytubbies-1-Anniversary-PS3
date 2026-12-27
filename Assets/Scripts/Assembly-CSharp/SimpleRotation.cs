using UnityEngine;

public class SimpleRotation : MonoBehaviour
{
	public Vector3 rotation;

	private void Update()
	{
		base.transform.Rotate(rotation * Time.deltaTime);
	}
}
