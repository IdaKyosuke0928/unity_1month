using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// 鍛冶屋で強化を行うためのスクリプト
public class Shop_BlackSmith : MonoBehaviour
{
	// 強化に必要なお金とアイテム、増える数値がまとめられたリスト
	[SerializeField] List<BlackSmith_Item> m_list = new List<BlackSmith_Item>();
	// 現在の強化値を受け取り保存する
	[SerializeField] PlayerStatus m_status;
	// プレイヤーのステータスを取得する
	[SerializeField] GameObject PlayerDungeonStatus;
	[SerializeField] AudioSource m_se;	// 強化音

	// 強化画面の親
	[SerializeField] GameObject m_buildMap;
	// 話しかけられるときのUI
	[SerializeField] GameObject m_speachBubble;

	// 現在の強化内容UI
	[SerializeField] TextMeshProUGUI m_nowWeaponLv;    // 現在の強化レベル
	[SerializeField] TextMeshProUGUI m_nowCapabilities; // 現在の性能

	// 次の強化内容のUI
	[SerializeField] TextMeshProUGUI m_nextWeaponLv;    // 次の強化レベル
	[SerializeField] TextMeshProUGUI m_nextCapabilities; // 次の性能
	[SerializeField] List<TextMeshProUGUI> m_materialList = new List<TextMeshProUGUI>();  // 強化に必要な素材リスト用
	[SerializeField] TextMeshProUGUI m_money;   // 必要な金額
	[SerializeField] GameObject m_warning;		// 施設レベルが足りないときのテキスト

	// 最大レベルになったら消すオブジェクト
	[SerializeField] GameObject m_nextUI;
	[SerializeField] GameObject m_arrow;

	// 強化決定ボタン
	[SerializeField] GameObject m_button;

	private bool m_isOpen;  // 強化画面が開いているか
	private int m_materialCount;	// 強化素材で所持している数

	// Start is called before the first frame update
	void Start()
    {
		if (!PlayerDungeonStatus)
		{
			PlayerDungeonStatus = GameObject.FindWithTag("playerDungeonStatus");
		}
		if(!m_se)
		{
			m_se = GameObject.FindWithTag("se_enhanse").GetComponent<AudioSource>();
		}
		m_isOpen = false;
		m_buildMap.SetActive(false);
		m_button.SetActive(false);
		m_warning.SetActive(false);
		m_speachBubble.SetActive(false);
	}

    // Update is called once per frame
    void Update()
    {
        if (m_isOpen)
        {
            if(Input.GetKey("r"))
			{
				m_isOpen = false;
				m_buildMap.SetActive(false);
			}
        }

		if(m_status.WeaponLevel + 1 >= m_list.Count)
		{
			// 最大まで強化されたら
			m_nextUI.SetActive(false);
			m_arrow.SetActive(false);
			m_nowWeaponLv.SetText("Max");
			m_nowCapabilities.SetText("Atk : +" + m_list[m_status.WeaponLevel].addAtk);
		}
		else
		{
			// UIの更新
			UpdateUi();
			// 作成可能か判断する
			CheckCanMake();
		}
    }

	private void OnTriggerStay2D(Collider2D other)
	{
        if (!m_isOpen)
        {
			m_speachBubble.SetActive(true);
        }

		if(!m_isOpen && other.gameObject.CompareTag("Player"))
		{
			if(Input.GetKey("e"))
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

	private void UpdateUi()
	{
		if (m_isOpen)
		{
			// 現在の状態
			m_nowWeaponLv.SetText((m_status.WeaponLevel + 1).ToString());
			m_nowCapabilities.SetText("Atk : +" + m_list[m_status.WeaponLevel].addAtk);

			// 次のレベルの情報
			m_nextWeaponLv.SetText((m_status.WeaponLevel + 2).ToString());
			m_nextCapabilities.SetText("Atk : +" + m_list[m_status.WeaponLevel + 1].addAtk);

			// 素材リスト
			int num = 0;
			foreach (var material in m_list[m_status.WeaponLevel + 1].materialList)
			{
				m_materialList[num].text = material.name;
				if(!CheckMaterial(material))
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

			m_money.SetText("必要金額 : " + m_list[m_status.WeaponLevel + 1].price);
			if (PlayerDungeonStatus.GetComponent<Player_DungeonStatus>().GetMoney() >= m_list[m_status.WeaponLevel + 1].price)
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

	// 作成可能かを判断してボタンをだす
	private void CheckCanMake()
	{
		if(m_status.BlackSmithLevel + 1 < m_list[m_status.WeaponLevel + 1].needLv)
		{
			// 施設レベルが足りていない
			m_warning.SetActive(true);
			m_button.SetActive(false);
		}
		else
		{
			if(m_warning.activeSelf)
			{
				// 警告文が出ているとき
				m_warning.SetActive(false);
			}

			m_materialCount = 0;
			// 作成可能か判断する
			foreach (var item in m_list[m_status.WeaponLevel + 1].materialList)
			{
				if (CheckMaterial(item))
				{
					m_materialCount++;
				}
			}

			// 必要素材がすべてそろっていたら
			if (m_materialCount == m_list[m_status.WeaponLevel + 1].materialList.Count)
			{
				// 所持金を確認する
				if (PlayerDungeonStatus.GetComponent<Player_DungeonStatus>().GetMoney() >= m_list[m_status.WeaponLevel + 1].price)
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
	}

	// 作成可能か判定する
	private bool CheckMaterial(Test_Item item)
	{
		// インベントリ内を探す
		if(!Inventory_City.instance.SearchInventory(item))
		{
			// インベントリ内に無かったら、アイテムボックスを探す
			if(!Stash_Box.instance.SearchInventory(item))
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
		// プレイヤーの攻撃力を増加
		PlayerDungeonStatus.GetComponent<Player_DungeonStatus>().AddBaseAtk(m_list[m_status.WeaponLevel + 1].addAtk);
		// アイテムを消費する
		foreach (var item in m_list[m_status.WeaponLevel + 1].materialList)
		{
			if(Inventory_City.instance.SearchInventory(item))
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
		PlayerDungeonStatus.GetComponent<Player_DungeonStatus>().DecreaseMoney(m_list[m_status.WeaponLevel + 1].price);

		// 強化段階を一つ上げる
		m_status.AddWeaponLevel();

		// 強化音
		m_se.Play();
	}

	// 強化画面が開かれているか
	public bool IsOpen()
	{
		return m_isOpen;
	}
}
