using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

// インベントリ内でステータスを表示する用
public class Player_StatusUi : MonoBehaviour
{
	[SerializeField] TextMeshProUGUI m_playerHp;
	[SerializeField] TextMeshProUGUI m_playerAtk;
	[SerializeField] TextMeshProUGUI m_playerLv;
	[SerializeField] TextMeshProUGUI m_playerExp;
	[SerializeField] TextMeshProUGUI m_playerMoney;
	[SerializeField] GameObject m_playerStatus;

	private int m_hp = 0;
	private int m_maxHp = 0;

	private int m_atk = 0;

	private int m_lv = 0;

	private int m_exp = 0;
	private int m_maxExp = 0;

	private int m_money = 0;

    // Start is called before the first frame update
    void Start()
    {
		m_playerStatus = GameObject.FindWithTag("playerDungeonStatus");
    }

    // Update is called once per frame
    void Update()
    {
        m_hp = m_playerStatus.GetComponent<Player_DungeonStatus>().GetCurrentHp();
        m_maxHp = m_playerStatus.GetComponent<Player_DungeonStatus>().GetMaxHp();

        m_atk = m_playerStatus.GetComponent<Player_DungeonStatus>().GetAtk();

		m_lv = m_playerStatus.GetComponent<Player_DungeonStatus>().GetLv();

		m_exp = m_playerStatus.GetComponent<Player_DungeonStatus>().GetCurrentExp();
		m_maxExp = m_playerStatus.GetComponent<Player_DungeonStatus>().GetNextExp();

		m_money = m_playerStatus.GetComponent <Player_DungeonStatus>().GetMoney();

		m_playerHp.SetText("HP: " + m_hp + " / " + m_maxHp);
		m_playerAtk.SetText("Atk: " + m_atk);
		m_playerLv.SetText("Lv. " + m_lv);
		m_playerExp.SetText("Exp: " + m_exp + " / " + m_maxExp);
		m_playerMoney.SetText(m_money.ToString());
	}
}
