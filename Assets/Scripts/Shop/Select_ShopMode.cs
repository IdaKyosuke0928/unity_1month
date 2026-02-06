using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 店のボタンを押したときの動き(イベントトリガー用)
public class Select_ShopMode : MonoBehaviour
{
	[SerializeField] GameObject m_shopManager;
	[SerializeField] GameObject m_shopBack; // ショップの商品一覧画面
	[SerializeField] GameObject m_inventory;    // 売却用のプレイヤーインベントリ

	private bool m_isShopOpen;
	private bool m_isInventoryOpen;

	// Start is called before the first frame update
	void Start()
	{
		if(!m_shopManager)
		{
			m_shopManager = GameObject.FindWithTag("shopManager");
		}
		m_isShopOpen = false;
		m_isInventoryOpen = false;
	}

	// 購入画面を開く(購入を押したとき)
	public void OpenBuyMenu()
	{
		if (!m_isShopOpen)
		{
			m_shopBack.SetActive(true);
			m_isShopOpen = true;
		}
	}

	// 売却画面を開く
	public void OpenSellMenu()
	{
		if (!m_isInventoryOpen)
		{
			m_inventory.SetActive(true);
			m_isInventoryOpen = true;
		}
	}

	// どの画面を閉じるかを判断する
	public void CloseMenu()
	{
		if(m_isInventoryOpen)
		{
			CloseSellMenu();
		}
		else if(m_isShopOpen)
		{
			CloseBuyMenu();
		}
		else
		{
			// 選択画面でやめるが押された時、店を閉じる
			m_shopManager.GetComponent<Shop_Manager>().CloseShop();
		}
	}

	// 売却画面を閉じる
	public void CloseSellMenu()
	{
		m_inventory.SetActive(false);
		m_isInventoryOpen = false;
	}

	// 購入画面を閉じる(購入画面でやめるを押したとき)
	public void CloseBuyMenu()
	{
		m_shopBack.SetActive(false);
		m_isShopOpen = false;
	}
}
