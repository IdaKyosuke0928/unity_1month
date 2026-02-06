using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// ステータスのUi
public class Player_Ui : MonoBehaviour
{
	// プレイヤーのダンジョン内でのステータスを取得する
	[SerializeField] GameObject PlayerDungeonStatus;

	// ---- hpゲージ関連 ----
	// 表示されるhpゲージ
	[SerializeField] GameObject PlayerHpBar;
	private Scrollbar m_bar;

	// ---- 経験値ゲージ関連 ----
	// 表示される経験値ゲージ
	[SerializeField] Image PlayerExp;

	// ---- レベル関連 ----
	[SerializeField] TextMeshProUGUI PlayerLevel;

	// ---- お金 ----
	[SerializeField] TextMeshProUGUI PlayerMoney;

	// Start is called before the first frame update
	void Start()
    {
        if(!PlayerDungeonStatus)
		{
			PlayerDungeonStatus = GameObject.FindWithTag("playerDungeonStatus");
		}
		m_bar = PlayerHpBar.GetComponent<Scrollbar>();
    }

    // Update is called once per frame
    void Update()
    {
		ManageHpGauge();
		ManageExpGauge();
		ManageLevel();
		ManageMoney();
	}

	// hpゲージを管理する
	private void ManageHpGauge()
	{
		float currentHp = PlayerDungeonStatus.GetComponent<Player_DungeonStatus>().GetCurrentHp();
		float maxHp = PlayerDungeonStatus.GetComponent<Player_DungeonStatus>().GetMaxHp();
		m_bar.size = currentHp / maxHp;
	}

	// 経験値ゲージの管理
	private void ManageExpGauge()
	{
		float nextExp = PlayerDungeonStatus.GetComponent<Player_DungeonStatus>().GetNextExp();
		float currentExp = PlayerDungeonStatus.GetComponent<Player_DungeonStatus>().GetCurrentExp();
		PlayerExp.fillAmount = currentExp / nextExp;
	}

	// レベルの表示
	private void ManageLevel()
	{
		PlayerLevel.SetText("Lv. {0}", PlayerDungeonStatus.GetComponent<Player_DungeonStatus>().GetLv());
	}

	// お金の表示
	private void ManageMoney()
	{
		PlayerMoney.SetText("{0}", PlayerDungeonStatus.GetComponent<Player_DungeonStatus>().GetMoney());
	}
}
