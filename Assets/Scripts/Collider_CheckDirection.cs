using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 衝突角度確認用
public class Collider_CheckDirection : MonoBehaviour
{
	private Collider2D m_col;
	private bool m_hit;

    // Start is called before the first frame update
    void Start()
    {
		m_col = GetComponent<Collider2D>();
		m_hit = false;
	}

    // Update is called once per frame
    void Update()
    {
        
    }

	private void OnTriggerEnter2D(Collider2D other)
	{
		if(other.gameObject.CompareTag("Wall"))
		{
			m_hit = true;
		}
	}

	// 壁との当たり判定のフラグを渡す
	public bool IsHit()
	{
		return m_hit;
	}

	// 方向転換後にフラグを折る
	public void ResetFlg()
	{
		m_hit = false;
	}
}
