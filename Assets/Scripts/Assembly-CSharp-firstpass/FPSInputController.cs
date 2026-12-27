using System.Collections;
using UnityEngine;

[AddComponentMenu("Character/FPS Input Controller")]
[RequireComponent(typeof(CharacterMotor))]
public class FPSInputController : MonoBehaviour
{
	private CharacterMotor motor;

	public float walkSpeed;

	public float runSpeed;

	private float speed = 6f;

	private float horizontal;

	private float vertical;

	private float jumpDis;

	private bool checkvertical;

	private void Awake()
	{
		Cursor.visible = false;
		if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-batchmode") < 0) Cursor.lockState = CursorLockMode.Locked;
		motor = GetComponent<CharacterMotor>();
	}

	private void Update()
	{
		Cursor.visible = false;
		if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-batchmode") < 0) Cursor.lockState = CursorLockMode.Locked;
		if(ConsolePad.Blocked){motor.inputMoveDirection=Vector3.zero;motor.inputJump=false;return;}
        horizontal = Input.GetAxisRaw("Horizontal");
		vertical = Input.GetAxisRaw("Vertical");
		Vector3 vector = new Vector3(horizontal, 0f, vertical);
		if (vector != Vector3.zero)
		{
			float magnitude = vector.magnitude;
			vector /= magnitude;
			magnitude = Mathf.Min(1f, magnitude);
			magnitude *= magnitude;
			vector *= magnitude;
			if (!GetComponent<AudioSource>().isPlaying)
			{
				GetComponent<AudioSource>().Play();
			}
		}
		else if (GetComponent<AudioSource>().isPlaying)
		{
			GetComponent<AudioSource>().Stop();
		}
		motor.inputMoveDirection = base.transform.rotation * vector;
		if (ConsolePad.Accept || Input.GetKeyDown(KeyCode.Space))
		{
			motor.inputJump = true;
		}
		else
		{
			motor.inputJump = false;
		}
		if ((vertical > 0.1f || vertical < -0.1f) && !checkvertical)
		{
			StartCoroutine(DoubleTapVertical());
		}
		if (ConsolePad.Run || Input.GetKey(KeyCode.LeftShift))
		{
			motor.movement.maxForwardSpeed = 12f;
			GetComponent<AudioSource>().pitch = 1.21f;
		}
		else
		{
			motor.movement.maxForwardSpeed = 6f;
			GetComponent<AudioSource>().pitch = 1f;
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
}
