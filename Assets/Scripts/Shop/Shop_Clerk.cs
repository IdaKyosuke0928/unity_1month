using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shop_Clerk : MonoBehaviour
{
	[SerializeField] GameObject m_shopManager;
	[SerializeField] List<Shop_List> m_list = new List<Shop_List>();    // 商品リスト
	[SerializeField] PlayerStatus m_playerStatus;   // 店のレベルを確認する
	[SerializeField] GameObject m_speachBubble;	

	// 買い物中か
	private bool m_isShopping = false;

    // Start is called before the first frame update
    void Start()
    {
		if(!m_shopManager)
		{
			m_shopManager = GameObject.FindWithTag("shopManager");
		}
		m_speachBubble.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
		if(m_isShopping)
		{
			if(Input.GetKey("r"))
			{
				CloseShop();
			}
		}
    }

	// 店の画面を表示する
	private void OpenShop()
	{
		m_shopManager.GetComponent<Shop_Manager>().OpenShop(m_list[m_playerStatus.ShopLevel]);
	}

	// 店の画面を閉じて、表示していた情報をリセット
	private void CloseShop()
	{
		m_shopManager.GetComponent<Shop_Manager>().CloseShop();
		m_isShopping = false;
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		if(!m_isShopping)
		{
			m_speachBubble.SetActive(true);
		}

		if(!m_isShopping && other.gameObject.CompareTag("Player") && Input.GetKey("e"))
		{
			m_isShopping = true;
			m_speachBubble.SetActive(false);
			// 範囲内でボタンを押すとショップが開く
			OpenShop();
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		if(m_isShopping && other.gameObject.CompareTag("Player"))
		{
			CloseShop();
		}

		if(other.gameObject.CompareTag("Player"))
		{
			m_speachBubble.SetActive(false);
		}
	}
}
