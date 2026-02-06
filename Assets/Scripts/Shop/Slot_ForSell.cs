using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Slot_ForSell : MonoBehaviour
{
	// インベントリ用Ui
	[SerializeField] Image icon;               // アイテムのアイコン
	private Test_Item item;               // スロットに格納されるアイテム
	[SerializeField] GameObject m_playerStatus;	

	// アイテムの詳細用Ui
	[SerializeField] GameObject Detail; //詳細の背景（アイテム詳細の親）
	[SerializeField] GameObject Collider;	// カーソル判定用
	[SerializeField] Image DetailIcon;  // アイテムの画像
	[SerializeField] TextMeshProUGUI DetailText;    // アイテムの説明
	[SerializeField] TextMeshProUGUI DetailPrice;   // アイテムの値段
	[SerializeField] TextMeshProUGUI DetailName;   // アイテムの名前
	[SerializeField] TextMeshProUGUI DetailType;   // アイテムの種類

	[SerializeField] AudioSource m_seSell;	// 売却SE

	private void Start()
	{
		if (!m_playerStatus)
		{
			m_playerStatus = GameObject.FindWithTag("playerDungeonStatus");
		}
		// 詳細を表示
		Detail.SetActive(false);

		// シーン開始時に中身があるかどうかで当たり判定の有無を決める
		if (item)
		{
			Collider.SetActive(true);
		}
		else
		{
			Collider.SetActive(false);
		}

		if(!m_seSell)
		{
			m_seSell = GameObject.FindWithTag("se_sell").GetComponent<AudioSource>();
		}
	}

	// アイテムを追加
	public void AddItem(Test_Item newItem)
	{
		// インベントリ用Uiの設定
		item = newItem;
		icon.sprite = newItem.icon;
		icon.enabled = true;
		Collider.SetActive(true);
	}

	// アイテムをクリア
	public void ClearItem()
	{
		// インベントリ用Uiのリセット
		item = null;
		icon.sprite = null;
		icon.enabled = false;
		ResetUi();
		Collider.SetActive(false);
	}

	// アイテムを売却
	public void ItemSell()
	{
		// アイテムに設定された売却額を所持金に追加する
		m_playerStatus.GetComponent<Player_DungeonStatus>().AddMoney(item.sell_price);

		// 売却音
		m_seSell.Play();

		// アイテムをインベントリから削除
		Inventory_City.instance.RemoveItem(item);
	}

	// アイテムの詳細を表示
	public void ShowDetail()
	{
		if (item == null) return;
		SetUi();
	}

	// アイテムの詳細を非表示
	public void HideDetail()
	{
		if (item == null) return;
		ResetUi();
	}

	// アイテムの詳細Uiをリセット
	private void ResetUi()
	{
		// 詳細用Uiのリセット
		DetailIcon.sprite = null;
		DetailText.SetText("");
		DetailPrice.SetText("");
		DetailName.SetText("");
		DetailType.SetText("");
		// 詳細を表示
		Detail.SetActive(false);
	}

	// アイテムのUiを設定
	private void SetUi()
	{
		// 詳細用Uiの設定
		DetailIcon.sprite = item.icon;
		DetailText.SetText(item.explain);
		DetailPrice.SetText("$" + item.sell_price.ToString());
		DetailName.SetText(item.name);
		DetailType.SetText(item.ItemType());
		// 詳細を表示
		Detail.SetActive(true);
	}
}
