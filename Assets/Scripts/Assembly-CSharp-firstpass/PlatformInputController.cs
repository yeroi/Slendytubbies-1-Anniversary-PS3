using System.Collections;
using UnityEngine;

[AddComponentMenu("Character/Platform Input Controller")]
[RequireComponent(typeof(CharacterMotor))]
public class PlatformInputController : MonoBehaviour
{
	public bool autoRotate = true;

	public float maxRotationSpeed = 360f;

	private CharacterMotor motor;

	private float horizontal;

	private float vertical;

	private float jumpDis;

	private float maxJump = 20f;

	private bool checkvertical;

	private void Awake()
	{
		motor = GetComponent<CharacterMotor>();
	}

	private void Update()
	{
		horizontal = Input.GetAxisRaw("Horizontal");
		vertical = Input.GetAxisRaw("Vertical");
		Vector3 vector = new Vector3(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"), 0f);
		if (vector != Vector3.zero)
		{
			float magnitude = vector.magnitude;
			vector /= magnitude;
			magnitude = Mathf.Min(1f, magnitude);
			magnitude *= magnitude;
			vector *= magnitude;
		}
		vector = Camera.main.transform.rotation * vector;
		Quaternion quaternion = Quaternion.FromToRotation(-Camera.main.transform.forward, base.transform.up);
		vector = quaternion * vector;
		motor.inputMoveDirection = vector;
		if (Input.GetButtonDown("Jump"))
		{
			motor.inputJump = false;
			jumpDis = 1f;
		}
		if (Input.GetButton("Jump") && jumpDis < maxJump)
		{
			jumpDis += Time.deltaTime * 3f;
		}
		if (Input.GetButtonUp("Jump"))
		{
			motor.jumping.baseHeight = jumpDis;
			motor.inputJump = true;
		}
		if (autoRotate && (double)vector.sqrMagnitude > 0.01)
		{
			Vector3 v = ConstantSlerp(base.transform.forward, vector, maxRotationSpeed * Time.deltaTime);
			v = ProjectOntoPlane(v, base.transform.up);
			base.transform.rotation = Quaternion.LookRotation(v, base.transform.up);
		}
	}

	private IEnumerator DoubleTapVertical()
	{
		checkvertical = true;
		float checkHold = 0f;
		while (vertical > 0.1f || vertical < -0.1f)
		{
			checkHold += Time.deltaTime;
			yield return new WaitForEndOfFrame();
		}
		if (checkHold < 0.24f)
		{
			yield return new WaitForSeconds(0.25f);
			if (vertical > 0.1f || vertical < -0.1f)
			{
				Debug.Log("Double tap");
			}
		}
		checkvertical = false;
	}

	private Vector3 ProjectOntoPlane(Vector3 v, Vector3 normal)
	{
		return v - Vector3.Project(v, normal);
	}

	private Vector3 ConstantSlerp(Vector3 from, Vector3 to, float angle)
	{
		float t = Mathf.Min(1f, angle / Vector3.Angle(from, to));
		return Vector3.Slerp(from, to, t);
	}
}
