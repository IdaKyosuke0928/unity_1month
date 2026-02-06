using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ショップ画面のUIを管理する
public class Shop_Manager : MonoBehaviour
{
	[SerializeField] GameObject m_shopUiParent; // 店の購入画面の親
	[SerializeField] GameObject m_shopSelect;   // モード選択用UI
	[SerializeField] GameObject m_shopSlider;   // 実際に購入ボタンを配置する親
	[SerializeField] GameObject m_shopButton;	// 購入ボタン
	[SerializeField] List<GameObject> m_playerUi = new List<GameObject>();
	[SerializeField] GameObject m_inventoryForSell;	// 売却用インベントリ

	// 表示されている商品管理用リスト
	private List<GameObject> m_shopList = new List<GameObject>();

	// ボタン同士の間隔
	private Vector2 m_firstButtonPos = new Vector2(0, 115);
	private Vector2 m_deffPos = new Vector2(0, -55);

	// 買い物中か
	private bool m_isShopping = false;


	// Start is called before the first frame update
	void Start()
    {
		m_shopSelect.SetActive(false);
		m_shopSlider.SetActive(false);
		m_inventoryForSell.SetActive(false);
	}

	private void Update()
	{
		if(!m_isShopping && m_shopList.Count != 0)
		{
			foreach (var button in m_shopList)
			{
				Destroy(button);
			}

			m_shopList.Clear();
		}
	}

	// 店の画面を表示する
	public void OpenShop(Shop_List list)
	{
		m_isShopping = true;

		int count = 0;  // 何個目のボタンかカウントする
		foreach (var item in list.ItemList())
		{
			GameObject button = Instantiate(m_shopButton, m_shopSlider.transform);
			button.GetComponent<Shop_Button>().SetItem(item);
			button.transform.localPosition = m_firstButtonPos + m_deffPos * count;
			m_shopList.Add(button);

			count++;
		}

		foreach(var ui in m_playerUi)
		{
			ui.SetActive(false);
		}
		m_shopSelect.SetActive(true);
	}

	public void CloseShop()
	{
		m_isShopping = false;

		// もしショップ画面が開いていたら閉じる
		if (m_shopSelect.activeSelf)
		{
			m_shopSelect.SetActive(false);
		}
		if (m_shopSlider.activeSelf)
		{
			m_shopSlider.SetActive(false);
		}
		if(m_inventoryForSell.activeSelf)
		{
			m_inventoryForSell.SetActive(false);
		}

		foreach (var ui in m_playerUi)
		{
			ui.SetActive(false);
		}
	}

	// ショップが開いているか
	public bool IsShopping() {  return m_isShopping; }
}
