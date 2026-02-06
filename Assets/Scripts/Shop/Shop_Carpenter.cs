using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static Carpenter_Item;

// 鍛冶屋で強化を行うためのスクリプト
public class Shop_Carpenter : MonoBehaviour
{
	// 強化に必要なお金とアイテム、増える数値がまとめられたリスト
	[SerializeField] List<Carpenter_Item> m_blackSmith = new List<Carpenter_Item>();
	[SerializeField] List<Carpenter_Item> m_shop = new List<Carpenter_Item>();

	// 現在の強化値を受け取り保存する
	[SerializeField] PlayerStatus m_status;
	// プレイヤーのステータスを取得する
	[SerializeField] GameObject PlayerDungeonStatus;

	// 強化画面の親
	[SerializeField] GameObject m_buildMap;
	[SerializeField] GameObject m_speachBubble;

	// 現在の施設内容のUI
	[SerializeField] TextMeshProUGUI m_nowFacilityLv;    // 現在の強化レベル
	[SerializeField] TextMeshProUGUI m_nowCapabilities; // 現在の性能

	// 次の施設内容のUI
	[SerializeField] TextMeshProUGUI m_nextFacilityLv;    // 次の強化レベル
	[SerializeField] TextMeshProUGUI m_nextCapabilities; // 次の性能
	[SerializeField] List<TextMeshProUGUI> m_materialList = new List<TextMeshProUGUI>();  // 強化に必要な素材リスト用
	[SerializeField] TextMeshProUGUI m_money;   // 必要な金額

	// 最大レベルになったら消すオブジェクト
	[SerializeField] GameObject m_nextUI;
	[SerializeField] GameObject m_arrow;

	// 強化決定ボタン
	[SerializeField] GameObject m_button;

	private bool m_isOpen;  // 強化画面が開いているか
	private int m_materialCount;    // 強化素材で所持している数
	private int m_level;	// 今確認している施設のレベル

	private enum Facility
	{
		Shop,
		BlackSmith,
	}

	private Facility m_facility;

	// Start is called before the first frame update
	void Start()
	{
		if (!PlayerDungeonStatus)
		{
			PlayerDungeonStatus = GameObject.FindWithTag("playerDungeonStatus");
		}
		// 最初は店の強化画面を表示する
		m_facility = Facility.Shop;
		m_level = m_status.ShopLevel;

		m_isOpen = false;
		m_buildMap.SetActive(false);
		m_button.SetActive(false);
		m_speachBubble.SetActive(false);
	}

	// Update is called once per frame
	void Update()
	{
		if (m_isOpen)
		{
			if (Input.GetKey("r"))
			{
				m_isOpen = false;
				m_buildMap.SetActive(false);
			}
		}

		// UIと確認する内容を確定する
		switch(m_facility)
		{
			case Facility.Shop:
				m_level = m_status.ShopLevel;   // 現在のレベルを指定

				if(m_level + 1 >= m_shop.Count)
				{
					// 最大レベルになったら
					m_nextUI.SetActive(false);
					m_arrow.SetActive(false);
					m_nowFacilityLv.SetText("Max");
					m_nowCapabilities.SetText(m_shop[m_level].explain);
				}
				else
				{
					// 最大レベルでない && 次の強化内容が表示できない
 					if(!m_nextUI.activeSelf)
					{
						m_nextUI.SetActive(true);
					}
					if(!m_arrow.activeSelf)
					{
						m_arrow.SetActive(true);
					}

					UpdateUi(m_shop);
					CheckCanMake(m_shop);
				}
				break;

			case Facility.BlackSmith:
				m_level = m_status.BlackSmithLevel;   // 現在のレベルを指定

				if(m_level + 1 >= m_blackSmith.Count)
				{
					// 最大レベルになったら
					m_nextUI.SetActive(false);
					m_arrow.SetActive(false);
					m_nowFacilityLv.SetText("Max");
					m_nowCapabilities.SetText(m_blackSmith[m_level].explain);
				}
				else
				{
					// 最大レベルでない && 次の強化内容が表示できない
					if (!m_nextUI.activeSelf)
					{
						m_nextUI.SetActive(true);
					}
					if (!m_arrow.activeSelf)
					{
						m_arrow.SetActive(true);
					}
					UpdateUi(m_blackSmith);
					CheckCanMake(m_blackSmith);
				}
				break;
		}
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		if (!m_isOpen)
		{
			m_speachBubble.SetActive(true);
		}

		if (!m_isOpen && other.gameObject.CompareTag("Player"))
		{
			if (Input.GetKey("e"))
			{
				m_isOpen = true;
				m_buildMap.SetActive(true);
				m_speachBubble.SetActive(false);
			}
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		m_speachBubble.SetActive(false);
		if (m_isOpen && other.gameObject.CompareTag("Player"))
		{
			m_isOpen = false;
			m_buildMap.SetActive(false);
		}
	}

	private void UpdateUi(List<Carpenter_Item> list)
	{
		if (m_isOpen)
		{
			// 現在の状態
			m_nowFacilityLv.SetText((m_level + 1).ToString());
			m_nowCapabilities.SetText(list[m_level].explain);

			// 次のレベルの情報
			m_nextFacilityLv.SetText((m_level + 2).ToString());
			m_nextCapabilities.SetText(list[m_level + 1].explain);

			// 素材リスト
			int num = 0;
			foreach (var material in list[m_level + 1].materialList)
			{
				m_materialList[num].text = material.name;
				if (!CheckMaterial(material))
				{
					// 足りていないアイテムを赤字で表示
					m_materialList[num].color = Color.red;
				}
				else
				{
					// 足りているアイテムは黒字
					m_materialList[num].color = Color.white;
				}
				num++;
			}

			m_money.SetText("必要金額 : " + list[m_level + 1].price);
			if (PlayerDungeonStatus.GetComponent<Player_DungeonStatus>().GetMoney() >= list[m_level + 1].price)
			{
				// 所持金が足りている時は白字
				m_money.color = Color.white;
			}
			else
			{
				// 所持金が足りていない時は赤字
				m_money.color = Color.red;
			}
		}
	}

	// 製作可能か判断してボタンを出す
	private void CheckCanMake(List<Carpenter_Item> list)
	{
		m_materialCount = 0;

		foreach (var material in list[m_level + 1].materialList)
		{
			if (CheckMaterial(material))
			{
				m_materialCount++;
			}
		}

		// 必要素材がすべてそろっていたら
		if (m_materialCount == list[m_level + 1].materialList.Count)
		{
			// 所持金を確認する
			if (PlayerDungeonStatus.GetComponent<Player_DungeonStatus>().GetMoney() >= list[m_level + 1].price)
			{
				// 所持金が足りている
				m_button.SetActive(true);
			}
			else
			{
				// 所持金が足りていない
				m_button.SetActive(false);
			}
		}
		else
		{
			m_button.SetActive(false);
		}
	}

	// 作成可能か判定する
	private bool CheckMaterial(Test_Item item)
	{
		// インベントリ内を探す
		if (!Inventory_City.instance.SearchInventory(item))
		{
			// インベントリ内に無かったら、アイテムボックスを探す
			if (!Stash_Box.instance.SearchInventory(item))
			{
				// どちらにも無いとき
				return false;
			}
		}

		return true;
	}

	// 強化決定ボタン
	public void Enter()
	{
		
		switch (m_facility)
		{
			case Facility.Shop:
				// アイテムを消費する
				foreach (var item in m_shop[m_status.ShopLevel + 1].materialList)
				{
					if (Inventory_City.instance.SearchInventory(item))
					{
						// インベントリ内にアイテムがある時
						Inventory_City.instance.RemoveItem(item);
					}
					else
					{
						// アイテムボックスにある時
						Stash_Box.instance.RemoveItem(item);
					}
				}
				// お金を消費する
				PlayerDungeonStatus.GetComponent<Player_DungeonStatus>().DecreaseMoney(m_shop[m_status.ShopLevel + 1].price);
				// 施設のレベルをあげる
				m_status.AddShopLevel();
				break;

			case Facility.BlackSmith:
				// アイテムを消費する
				foreach (var item in m_blackSmith[m_status.BlackSmithLevel + 1].materialList)
				{
					if (Inventory_City.instance.SearchInventory(item))
					{
						// インベントリ内にアイテムがある時
						Inventory_City.instance.RemoveItem(item);
					}
					else
					{
						// アイテムボックスにある時
						Stash_Box.instance.RemoveItem(item);
					}
				}
				// お金を消費する
				PlayerDungeonStatus.GetComponent<Player_DungeonStatus>().DecreaseMoney(m_blackSmith[m_status.BlackSmithLevel + 1].price);
				// 施設のレベルをあげる
				m_status.AddBlackSmithLevel();
				break;
		}
	}

	// 強化する施設を変更する(ボタンに割り当てる)
	public void ChangeShop()
	{
		// 売店に変更する
		m_facility = Facility.Shop;
	}

	public void ChangeBlackSmith()
	{
		// 鍛冶屋に変更する
		m_facility = Facility.BlackSmith;
	}

	// 強化画面が開いているか
	public bool IsOpen()
	{
		return m_isOpen;
	}
}
