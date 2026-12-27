using System.Collections;
using UnityEngine;

public class CustardCounter : MonoBehaviour
{
	public bool showcounter;

	public int remainingamount;

	public bool isshowing;

	private void Start()
	{
	}

	private void Update()
	{
		if (showcounter)
		{
			remainingamount = GameObject.FindGameObjectsWithTag("custard").Length;
			base.gameObject.GetComponent<GUIText>().text = remainingamount + " Custards Remaining";
			if (PlayerPrefs.GetInt("language") == 1)
			{
				base.gameObject.GetComponent<GUIText>().text = remainingamount + " Tubipapillas Restantes";
			}
			if (PlayerPrefs.GetInt("language") == 2)
			{
				base.gameObject.GetComponent<GUIText>().text = remainingamount + " Custards Over";
			}
			if (PlayerPrefs.GetInt("language") == 3)
			{
				base.gameObject.GetComponent<GUIText>().text = remainingamount + " Kaker Mangler";
			}
			if (PlayerPrefs.GetInt("language") == 4)
			{
				base.gameObject.GetComponent<GUIText>().text = remainingamount + " Custards";
			}
			if (PlayerPrefs.GetInt("language") == 5)
			{
				base.gameObject.GetComponent<GUIText>().text = remainingamount + " Custards";
			}
			if (PlayerPrefs.GetInt("language") == 6)
			{
				base.gameObject.GetComponent<GUIText>().text = remainingamount + " Custards";
			}
			if (PlayerPrefs.GetInt("language") == 7)
			{
				base.gameObject.GetComponent<GUIText>().text = remainingamount + " Tane Muhallebi Topla";
			}
			if (!isshowing)
			{
				StartCoroutine(ShowNow());
			}
		}
		if (Input.GetKeyDown(KeyCode.C))
		{
			showcounter = true;
		}
	}

	private IEnumerator ShowNow()
	{
		isshowing = true;
		base.gameObject.GetComponent<GUIText>().enabled = true;
		yield return new WaitForSeconds(5f);
		base.gameObject.GetComponent<GUIText>().enabled = false;
		showcounter = false;
		isshowing = false;
	}
}
