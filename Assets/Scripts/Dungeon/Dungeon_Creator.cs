using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dungeon_Creator : MonoBehaviour
{
	// ダンジョンのマッププレハブを作成する
	[SerializeField] List<GameObject> m_mapList = new List<GameObject>();
	private GameObject m_activeMap;	// 現在生成されているマップ

    // Start is called before the first frame update
    void Start()
    {
		// 最初だけマップは確定
        m_activeMap = Instantiate(m_mapList[0]);
    }

    // Update is called once per frame
    void Update()
    {
        if(!m_activeMap)
		{
			int random = UnityEngine.Random.Range(0, m_mapList.Count);
			m_activeMap = Instantiate(m_mapList[random]);
		}
    }

	// 階層クリア後にマップを作成しなおす
	public void NextFloor()
	{
		Destroy(m_activeMap);
		m_activeMap = null;
	}
}
