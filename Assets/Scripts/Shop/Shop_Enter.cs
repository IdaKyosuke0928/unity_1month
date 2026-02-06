using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 店に入る(店のドア前のコライダーにアタッチする)
public class Shop_Enter : MonoBehaviour
{
	[SerializeField] GameObject m_fadeManager;
	[SerializeField] GameObject m_pointToEnterShop; // 店に入った時にテレポートする場所
	[SerializeField] AudioSource m_source;

    // Start is called before the first frame update
    void Start()
    {
		m_fadeManager = GameObject.FindWithTag("fadeManager");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

	private void OnTriggerEnter2D(Collider2D other)
	{
		if(other.gameObject.CompareTag("Player"))
		{
			StartCoroutine(Fade(other.gameObject));
		}
	}

	private IEnumerator Fade(GameObject player)
	{
		// 入店音
		m_source.Play();

		// フェードイン
		yield return m_fadeManager.GetComponent<FadeManager_ForCity>().StartCoroutine("FadeIn");

		// プレイヤーをテレポート
		player.transform.position = m_pointToEnterShop.transform.position;

		// カメラをプレイヤーに合わせる
		player.GetComponent<Player_Move_City>().MoveCam();

		// 少し待つ
		yield return new WaitForSeconds(2);


		// フェードアウト
		yield return m_fadeManager.GetComponent<FadeManager_ForCity>().StartCoroutine("FadeOut");
	}
}
