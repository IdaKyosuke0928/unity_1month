using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// アイテムボックスの動き
public class StashBox_Move : MonoBehaviour
{
	[SerializeField] GameObject StashUi;    // アイテムボックスのUI
	private Animator m_anim;
	private bool m_isOpen;

	// Start is called before the first frame update
	void Start()
	{
		// 最初は隠しておく
		StashUi.SetActive(false);
	}

	private void Update()
	{
		if (m_isOpen)
		{
			if (Input.GetKey("r"))
			{
				m_isOpen = false;
				StashUi.SetActive(false);
			}
		}
	}

	private void OnCollisionStay2D(Collision2D other)
	{
		// アイテムボックスが開いていない && プレイヤーがアイテムボックスの近くにいる
		if (!m_isOpen && other.gameObject.CompareTag("Player"))
		{
			if (Input.GetKey("e"))
			{
				m_isOpen = true;
				StashUi.SetActive(true);
			}
		}
	}

	private void OnCollisionExit2D(Collision2D other)
	{
		// アイテムボックスから離れたときにアイテムボックスが開かれていたら閉じる
		if (m_isOpen && other.gameObject.CompareTag("Player"))
		{
			m_isOpen = false;
			StashUi.SetActive(false);
		}
	}

	public bool IsOpen()
	{
		return m_isOpen;
	}
}
