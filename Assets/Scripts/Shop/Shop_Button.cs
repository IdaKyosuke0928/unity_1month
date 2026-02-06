using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Shop_Button : MonoBehaviour
{
	private Test_Item m_item;   // ボタンの商品
	[SerializeField] GameObject m_playerStatus;
	[SerializeField] Image m_icon;
	[SerializeField] TextMeshProUGUI m_name;
	[SerializeField] TextMeshProUGUI m_price;
	[SerializeField] AudioSource m_register;

	private bool m_isSet;	// アイテムの情報を設定し終わったか

    // Start is called before the first frame update
    void Start()
    {
		m_isSet = false;
		if(!m_playerStatus)
		{
			m_playerStatus = GameObject.FindWithTag("playerDungeonStatus");
		}

		if(!m_register)
		{
			m_register = GameObject.FindWithTag("se_buy").GetComponent<AudioSource>();
		}
	}

    // Update is called once per frame
    void Update()
    {
        if(!m_isSet && m_item)
		{
			m_icon.sprite = m_item.icon;
			m_name.SetText(m_item.name);
			m_price.SetText("$" + m_item.buy_price);
			m_isSet = true;
		}
		else if(m_isSet)
		{
			SetPriceColor();
		}
    }

	// ボタンにアイテムを設定する
	public void SetItem(Test_Item item)
	{
		m_item = item;
	}

	// 所持金を参照 -> 買えるなら金額を黒、買えないなら金額を赤色に変更
	private void SetPriceColor()
	{
		if(m_item.buy_price > m_playerStatus.GetComponent<Player_DungeonStatus>().GetMoney())
		{
			// 金額が足りていない
			m_price.color = Color.red;
		}
		else
		{
			m_price.color= Color.black;
		}
	}

	// 実際の購入処理
	public void BuyItem()
	{
        if (m_item.buy_price <= m_playerStatus.GetComponent<Player_DungeonStatus>().GetMoney())
        {
			// 金額が足りているとき
			if(Inventory_City.instance.AddItem(m_item))
			{
				// アイテムをインベントリに追加出来たら金額を減らす
				m_playerStatus.GetComponent<Player_DungeonStatus>().DecreaseMoney(m_item.buy_price);
				// 購入音を鳴らす
				m_register.Play();
			}
		}
    }
}
