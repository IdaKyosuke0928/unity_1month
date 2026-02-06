using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

// プレイヤーがダンジョン内でだけ使えるステータス（街に戻ったらリセットされる）
public class Player_DungeonStatus : MonoBehaviour
{
	[SerializeField] PlayerStatus m_playerStatus;
	[SerializeField] int NeedExp = 0;   // lv1 -> lv2に必要な経験値
	[SerializeField] GameObject Player;

	// ダンジョン内のステータス
	private int m_maxHp;
	private int m_currentHp;
	private int m_atk;
	private int m_money;
	private int m_lv;   // レベル

	// レベルアップに関する値
	private int m_needExp;	// 次のレベルに必要な経験値
	private int m_currentExp;	// 現在の経験値

    // Start is called before the first frame update
    void Start()
    {
		if(!Player)
		{
			Player = GameObject.FindWithTag("Player");
		}

		// 最初のステータスを決定
		m_maxHp = m_playerStatus.firstHp;
		m_currentHp = m_maxHp;
		m_atk = m_playerStatus.firstAtk;
		m_money = m_playerStatus.firstMoney;
		m_lv = 1;   // レベルは1からスタート
		m_needExp = NeedExp;
		m_currentExp = 0;
	}

	// ---- ステータスを取得 ----
	public int GetMaxHp() { return m_maxHp; }
	public int GetCurrentHp() { return m_currentHp; }
	public int GetAtk() {  return m_atk; }
	public int GetLv() {  return m_lv; }
	public int GetNextExp() { return m_needExp; }
	public int GetCurrentExp() {  return m_currentExp; }
	public int GetMoney() { return m_money; }

	// ---- ステータス強化 ----
	public void AddHp(int add)
	{
		m_maxHp += add;
		m_playerStatus.SetMaxHp(m_maxHp);
	}
	// ダンジョン内での攻撃力を強化
	public void AddAtk(int add)
	{
		m_atk += add;
		m_playerStatus.SetAtk(m_atk);
	}

	// ベースになる攻撃力を強化
	public void AddBaseAtk(int add)
	{
		m_playerStatus.SetCityAtk(add);
	}

	public void AddLv() { m_lv++; }
	public void AddMoney(int money)
	{ 
		m_money += money;
		m_playerStatus.SetMoney(m_money);
	}
	// ---- ステータス減少 ----
	public void DecreaseHp(int dec) 
	{
		m_maxHp -= dec;
		if(m_maxHp <= m_currentHp)
		{
			// 現在の体力を最大体力が下回ったら現在の体力を合わせる
			m_currentHp = m_maxHp;
		}
		m_playerStatus.SetMaxHp(m_maxHp);
		m_playerStatus.SetCurrentHp(m_currentHp);
	}
	public void DecreaseAtk(int dec) { m_atk -= dec; }
	public void DecreaseLv() 
	{
		m_lv--;
		m_playerStatus.SetLv(m_lv);
	}
	public void DecreaseMoney(int money) 
	{
		m_money -= money;
		m_playerStatus.SetMoney(m_money);
	}

	// ダメージを受ける処理
	public void GetHit(int dmg)
	{
		if (Player.GetComponent<Player_Move>().IsGetHit()) return;

		m_currentHp -= dmg;
		if(m_currentHp <= 0)
		{
			m_currentHp = 0;
		}

		m_playerStatus.SetCurrentHp(m_currentHp);
	}

	// 体力を回復する処理
	public void Heal(int heal)
	{
		m_currentHp += heal;
		if(m_currentHp >= m_maxHp)
		{
			m_currentHp = m_maxHp;
		}
		m_playerStatus.SetCurrentHp(m_currentHp);
	}

	// 経験値の加算 -> レベルアップ
	public void AddExp(int exp)
	{
		m_currentExp += exp;

		// レベルアップ処理
		if(m_currentExp >= m_needExp)
		{
			// 上がる分はまとめてあげる
			do
			{
				// あふれた分の経験値は持ち越し
				m_currentExp -= m_needExp;
				// 次のレベルに必要な経験値を増やす
				m_needExp = (int)(m_needExp * 1.3f);
				AddHp((int)(m_currentHp * 1.2f));
				// レベルアップ
				m_lv++;
			}while(m_currentExp >= m_needExp);
		}

		m_playerStatus.SetLv(m_lv);
	}
}
