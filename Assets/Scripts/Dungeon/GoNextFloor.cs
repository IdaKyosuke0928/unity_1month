using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ダンジョン内で次のフロアに進む階段にアタッチする
public class GoNextFloor : MonoBehaviour
{
	private bool m_isArrival;

    // Start is called before the first frame update
    void Start()
    {
		m_isArrival = false;

	}

    // Update is called once per frame
    void Update()
    {
        
    }

	private void OnTriggerEnter2D(Collider2D other)
	{
		// プレイヤーが階段に到着したとき
		if(other.gameObject.CompareTag("Player"))
		{
			m_isArrival = true;
		}
	}

	public bool IsArrival()
	{
		return m_isArrival;
	}
}
