using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// シーン開始時にプレイヤーのステータスを設定する
public class Start_SceneCity : MonoBehaviour
{
	[SerializeField] PlayerStatus m_status;
	[SerializeField] Dungeon_Information m_info;
	[SerializeField] Dungeon_Light m_light;

    // Start is called before the first frame update
    void Start()
    {
		// 所持金とアイテム以外をリセットする
        m_status.ReturnCity();
		// ダンジョンの攻略情報をリセットする
		m_info.ResetFloor();
		// ダンジョン内での明かりをリセット
		m_light.ResetIntencity();
    }
}
