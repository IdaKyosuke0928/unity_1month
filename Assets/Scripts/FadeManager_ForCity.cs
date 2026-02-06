using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FadeManager_ForCity : MonoBehaviour
{
	[SerializeField] GameObject m_canvas;
	private CanvasGroup m_canvasGroup;
	[SerializeField] float m_duration;	// フェードに掛ける時間
	private bool m_isFade;	// フェード中かどうか

    // Start is called before the first frame update
    void Start()
    {
		m_isFade = false;
		m_canvasGroup = m_canvas.GetComponent<CanvasGroup>();
		// フェード用の背景は透明に
		m_canvasGroup.alpha = 0f;
		m_canvas.SetActive(false);
	}

	// フェードイン
	public IEnumerator FadeIn()
	{
		Debug.Log("fade in");
		m_isFade = true;
		// 最初にキャンバスをアクティブに
		m_canvas.SetActive(true);

		yield return StartCoroutine(GroupFade(1, m_canvasGroup, m_duration));
	}

	// フェードアウト
	public IEnumerator FadeOut()
	{
		Debug.Log("fade out");
		yield return StartCoroutine(GroupFade(0, m_canvasGroup, m_duration));

		// 最後にキャンバスを非アクティブに
		m_canvas.SetActive(false);

		m_isFade = false;
	}

	// 子オブジェクトもまとめてフェードする
	public IEnumerator GroupFade(float targetAlpha, CanvasGroup texture, float duration)
	{
		float startAlpha = texture.alpha;
		float time = 0;

		while (time < duration)
		{
			time += Time.deltaTime;
			float change = Mathf.Lerp(startAlpha, targetAlpha, time / duration);
			texture.alpha = change;
			yield return null;
		}
		texture.alpha = targetAlpha;
	}

	// テキストをフェードする
	public IEnumerator TextFade(float targetAlpha, TextMeshProUGUI text, float duration)
	{
		float startAlpha = text.color.a;
		float time = 0;

		while (time < duration)
		{
			time += Time.deltaTime;
			float change = Mathf.Lerp(startAlpha, targetAlpha, time / duration);
			text.color = new Color(text.color.r, text.color.g, text.color.b, change);
			yield return null;
		}
		text.color = new Color(text.color.r, text.color.g, text.color.b, targetAlpha);
	}

	public bool IsFade()
	{
		return m_isFade;
	}
}
