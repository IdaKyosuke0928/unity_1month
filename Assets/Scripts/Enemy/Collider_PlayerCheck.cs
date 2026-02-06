using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collider_PlayerCheck : MonoBehaviour
{
	private bool m_isCheck; // プレイヤーを認識したかどうか

    // Start is called before the first frame update
    void Start()
    {
		m_isCheck = false;
	}

    // Update is called once per frame
    void Update()
    {
        
    }

	private void OnTriggerEnter2D(Collider2D other)
	{
		if(other.gameObject.CompareTag("Player"))
		{
			m_isCheck = true;
		}
	}

	public bool IsCheck()
	{
		return m_isCheck;
	}
}
