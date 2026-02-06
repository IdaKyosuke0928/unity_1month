using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 宝箱を生成する
public class Dungeon_SpawnChest : MonoBehaviour
{
	// 宝箱の生成ポイント候補の親
	[SerializeField] GameObject m_pointParent;
	// 実際に抽選に使うリスト
	private List<GameObject> m_chestSpawnCopy = new List<GameObject>();
	// 生成された宝箱のリスト
	private List<GameObject> m_activeChestList = new List<GameObject>();

	// 生成する宝箱のリスト
	[SerializeField] List<GameObject> m_chest = new List<GameObject>();

	// 生成する宝箱の数
	[SerializeField] int m_chestNum = 0;

	private bool m_isSpawned = false;	// 生成が終わったか

    // Start is called before the first frame update
    void Start()
    {
		// 生成ポイントを取得する
		foreach(Transform point in m_pointParent.transform)
		{
			m_chestSpawnCopy.Add(point.gameObject);
		}
    }

    // Update is called once per frame
    void Update()
    {
		// 一回だけ宝箱を生成する
		if (m_isSpawned) return;

		for(int i = 0; i < m_chestNum; i++)
		{
			// リストの長さまでの範囲でランダム選択
			int random = UnityEngine.Random.Range(0, m_chestSpawnCopy.Count);
			int chest = UnityEngine.Random.Range(0, m_chest.Count);

			// 宝箱を配置する
			m_activeChestList.Add(Instantiate(m_chest[chest], m_chestSpawnCopy[random].transform.position, Quaternion.identity));

			// 選択された候補を削除する
			m_chestSpawnCopy.Remove(m_chestSpawnCopy[random]);
		}

		m_isSpawned = true;
    }

	// フロア変更前に宝箱を削除する
	public void RemoveChest()
	{
		foreach(var chest in m_activeChestList)
		{
			Destroy(chest);
		}
	}
}
