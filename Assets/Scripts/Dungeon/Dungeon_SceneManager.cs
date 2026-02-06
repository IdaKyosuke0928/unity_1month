using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Dungeon_SceneManager : MonoBehaviour
{
	[SerializeField] PlayerStatus m_status; // 死亡時に持ち物をリセットする
	[SerializeField] GameObject m_player;	// プレイヤーの死亡アニメーションの終了を受け取る

    // Start is called before the first frame update
    void Start()
    {
        if(!m_player)
		{
			m_player = GameObject.FindWithTag("Player");
		}
    }

    // Update is called once per frame
    void Update()
    {
		// 死亡アニメーションが終了したら
        if(m_player.GetComponent<Player_Move>().IsDeath())
		{
			// プレイヤーの所持品をリセット
			m_status.ResetStatus();
			// 街に返される
			SceneManager.LoadScene("Scene_City");
		}
    }
}
