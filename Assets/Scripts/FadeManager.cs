using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class FadeManager : MonoBehaviour
{
	// 自身は画面のフェードインとフェードアウトを行う
	[SerializeField] CanvasGroup m_canvas;
	[SerializeField] GameObject m_floorText;
	private TextMeshProUGUI floorText;
	[SerializeField] float m_duration;
	[SerializeField] Dungeon_Information m_info;    // ダンジョンの階層をカウントする

	// ゲーム開始後にフェードしてからアクティブにするオブジェクト
	[SerializeField] GameObject m_chestSpawner;
	[SerializeField] GameObject m_enemySpawner;

	private bool m_endFade;	// フェードが終了したか

	private void Start()
	{
		m_endFade = false;
		// 黒い背景は初めから出ている
		m_canvas.alpha = 1;
		// テキストだけ隠れている
		floorText = m_floorText.GetComponent<TextMeshProUGUI>();
		floorText.alpha = 0;

		StartCoroutine(StartFade());
	}

	private void Update()
	{

	}

	// 画面のフェードインからフェードアウト(フロア開始時)
	public IEnumerator StartFade()
	{
		// 階層を足す
		m_info.AddFloor();

		// 現在の階層をテキストを設定する
		floorText.SetText("洞窟 " + m_info.GetFloor() + "階");

		// 現在の階層のテキストを表示
		m_floorText.SetActive(true);

		// フェードイン
		StartCoroutine(TextFade(1, floorText, m_duration));

		yield return new WaitForSeconds(2);

		m_chestSpawner.SetActive(true);
		m_enemySpawner.SetActive(true);

		// 全体のフェードアウト
		StartCoroutine(GroupFade(0, m_canvas, m_duration));

		// 現在の階層のテキストを非表示
		m_floorText.SetActive(false);

		// フェード終了フラグを立てる
		m_endFade = true;

		yield return null;
	}

	// 画面のフェードイン(フロア終了時)
	public IEnumerator EndFade()
	{
		// フェードイン
		StartCoroutine(GroupFade(1, m_canvas, m_duration));

		yield return null;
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

	public bool FinishFade()
	{
		return m_endFade;
	}
}
