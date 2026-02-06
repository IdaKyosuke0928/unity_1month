using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ボタンにカーソルが重なった時などの動き
public class Button_Move : MonoBehaviour
{
	[SerializeField] GameObject m_buttonFrame;  // カーソルが重なっているボタンのフレーム

	private void Start()
	{
		m_buttonFrame.SetActive(false);
	}

	// カーソルが重なっているボタンのフレームを表示する(イベントトリガー用)
	public void OnCursor()
	{
		m_buttonFrame.SetActive(true);
	}

	// カーソルが離れたときにフレームを隠す
	public void ExitCursor()
	{
		m_buttonFrame.SetActive(false);
	}

	// ボタンを押された時にフレームを隠す
	public void DownCursor()
	{
		m_buttonFrame.SetActive(false);
	}
}
