using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ダンジョン内の宝箱の動きを設定
public class Chest_Dungeon : MonoBehaviour
{
	[SerializeField] Chest_ItemList m_itemList;	// アイテムテーブル
	private GameObject m_item;	// チェストから出てくるアイテム
	private Animator m_anim;
	private bool m_isOpened;	// チェストが開けられたか

    // Start is called before the first frame update
    void Start()
    {
        m_anim = GetComponent<Animator>();

		// 最初に自分が持っているアイテムを決めておく
		int random = UnityEngine.Random.Range(0, m_itemList.ItemList.Count);
		m_item = m_itemList.ItemList[random];
		m_isOpened = false;
	}

	private void OnCollisionStay2D(Collision2D other)
	{
		// プレイヤーが宝箱の近くでEキーを押したら箱が開く
		if(!m_isOpened && other.gameObject.CompareTag("Player"))
		{
			// プレイヤーのインタラクトボタンを表示する
			other.gameObject.GetComponent<Player_Move>().ShowButton();
			if (!m_isOpened && Input.GetKey("e"))
			{
				m_anim.SetTrigger("isOpen");
				m_isOpened = true;
				// プレイヤーのインタラクトボタンを非表示にする
				other.gameObject.GetComponent<Player_Move>().HideButton();
			}
		}
	}

	private void OnCollisionExit2D(Collision2D other)
	{
		// プレイヤーが宝箱の近くでEキーを押したら箱が開く
		if (!m_isOpened && other.gameObject.CompareTag("Player"))
		{
			// プレイヤーのインタラクトボタンを非表示にする
			other.gameObject.GetComponent<Player_Move>().HideButton();
		}
	}

	// 自分の位置にアイテムを生成する
	public void InstantiateItem()
	{
		Instantiate(m_item, transform.position, Quaternion.identity);
	}
}
