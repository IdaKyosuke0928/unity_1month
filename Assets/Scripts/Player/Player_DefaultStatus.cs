using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ほかのオブジェクトに対してステータスを受け渡すオブジェクト（街で強化可能）
public class Player_DefaultStatus : MonoBehaviour
{
	[SerializeField] PlayerStatus m_playerStatus;
	private int m_hp = 0;
	private int m_atk = 0;
	private int m_money = 0;

	private void Start()
	{
		m_atk = m_playerStatus.firstAtk;
		m_money = m_playerStatus.firstMoney;
	}

	// 体力取得
	public int GetHp() { return m_hp; }

	// 攻撃力取得
	public int GetAtk() { return m_atk; }

	// 所持金取得
	public int GetMoney() { return m_money; }

	// 体力強化
	public void AddHp(int add)
	{
		m_hp += add;
	}

	// 攻撃力強化
	public void AddAtk(int add)
	{
		m_atk += add;
		m_playerStatus.SetAtk(m_atk);
	}

	// 所持金増減
	public void SetMoney(int money)
	{
		m_money += money;
		m_playerStatus.SetMoney(money);
	}
}
