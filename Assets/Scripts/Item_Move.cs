using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Item_Move : MonoBehaviour
{
	[SerializeField] float m_spawnUpPower = 0.02f;	// 生成時にかかる力
	private Collider2D m_collider2D;
	private Vector2 m_position; // 生成時の座標を覚えておくよう
	private bool m_isJumped;    // 生成時の跳ねが終わったか
	private Vector2 m_addPower;   // 生成時にかかる力
	[SerializeField] float m_upHeight = 2.0f;	// 跳ねる高さ
	private Vector2 m_upPos;

	private Vector2 m_floatSpeed = new Vector2(0, 0.1f);    // 生成されてから回収されるまで揺れる時のスピード
	private bool m_floatDir;    // 揺れる向き
	private float m_countTime;  // 時間計測
	private float m_floatTime = 1.0f;	// 揺れる時間

    // Start is called before the first frame update
    void Start()
    {
		// 生成時は当たり判定なし
		m_collider2D = GetComponent<Collider2D>();
		m_collider2D.enabled = false;
		m_position = transform.position;
		m_isJumped = false;
		m_addPower = new Vector2(0, m_spawnUpPower);
		m_floatDir = false;
		m_countTime = 0;
		m_upPos = new Vector2(m_position.x, m_position.y + m_upHeight);
	}

    // Update is called once per frame
    void Update()
    {
        if(!m_isJumped)
		{
			// 跳ねる
			transform.position = (Vector2)transform.position + m_addPower * Time.deltaTime * (m_floatDir ? -1 : 1);

			if (transform.position.y >= m_upPos.y)
			{
				// 跳ねる高さを超えたらフラグ反転
				m_floatDir = true;
			}
			else if(transform.position.y <= m_position.y)
			{
				m_floatDir = false;
				m_collider2D.enabled = true;
				m_isJumped = true;
			}
		}
		else
		{
			m_countTime += Time.deltaTime;

			if(m_countTime >= m_floatTime)
			{
				m_countTime = 0;
				m_floatDir = !m_floatDir;
			}
			else
			{
				transform.position = (Vector2)transform.position + m_floatSpeed * (m_floatDir ? 1 : -1) * Time.deltaTime;
			}
		}
    }
}
