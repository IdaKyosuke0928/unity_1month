using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Dungeon_SpawnEnemy : MonoBehaviour
{
	[SerializeField] GameObject m_pointParent;  // 生成位置の親
	[SerializeField] List<Spawn_EnemyList> m_enemyList = new List<Spawn_EnemyList>();   // 出現する敵のリスト
	private Spawn_EnemyList m_selectedList;
	[SerializeField] Dungeon_Information m_info;	// 今が何階か
	private List<GameObject> m_enemy = new List<GameObject>();
	[SerializeField] int m_turningFloor1;
	[SerializeField] int m_turningFloor2;
	private List<GameObject> m_list = new List<GameObject>();	// 抽選用のリスト

	private List<GameObject> m_spawnedEnemy = new List<GameObject>();  // 現在生成されている敵
	[SerializeField] int m_enemyNum;	// 生成される敵の上限

	[SerializeField] float m_spawnCoolTime = 0; // 生成数が上限でないときに、敵を生成するまでの時間
	private float m_countTime = 0;  // 時間カウント用

	private int m_pointNum = 0; // 生成位置の候補の数
	private bool m_finish;	// 階層が変わるので再生成しないフラグ

    // Start is called before the first frame update
    void Start()
    {
		// 最初に生成位置をコピーする
		foreach(Transform point in m_pointParent.transform)
		{
			m_list.Add(point.gameObject);
		}

		// 今回使用する敵のリスト
		if(m_turningFloor2 <= m_info.GetFloor())
		{
			m_selectedList = m_enemyList[2];
		}
		else if(m_turningFloor1 <= m_info.GetFloor())
		{
			m_selectedList = m_enemyList[1];
		}
		else
		{
			m_selectedList = m_enemyList[0];
		}

		foreach(var list in m_selectedList.enemy)
		{
			m_enemy.Add(list);
		}

		m_pointNum = m_list.Count;
		m_finish = false;
		SpawnEnemy();
    }

    // Update is called once per frame
    void Update()
    {
		if (m_finish) return;

		// 生成ポイントリストが減っているとき
		if(m_list.Count != m_pointNum)
		{
			// いったん要素を全削除
			m_list.Clear();
			foreach (Transform point in m_pointParent.transform)
			{
				m_list.Add(point.gameObject);
			}
		}

		// 敵が倒されたときにリストから除外する
		for(int i = 0; i < m_spawnedEnemy.Count; i++)
		{
			if (m_spawnedEnemy[i].GetComponent<Enemy_Move>().IsDeath())
			{
				m_spawnedEnemy.Remove(m_spawnedEnemy[i]);
			}
		}

		// 生成されている敵が生成数の上限より少ないとき
        if(m_spawnedEnemy.Count < m_enemyNum)
		{
			m_countTime += Time.deltaTime;
			if(m_countTime >= m_spawnCoolTime)
			{
				SpawnEnemy();
			}
		}
    }

	private void SpawnEnemy()
	{
		for (int i = m_spawnedEnemy.Count; i < m_enemyNum; i++)
		{
			int random = UnityEngine.Random.Range(0, m_list.Count);
			int enemy = UnityEngine.Random.Range(0, m_enemy.Count);

			// 敵を生成してリストに追加する
			m_spawnedEnemy.Add(Instantiate(m_enemy[enemy], m_list[random].transform.position, Quaternion.identity));
			// 選択された候補をリストから除外
			m_list.Remove(m_list[random]);
		}
	}

	// フロア変更前に生成されている敵をすべて削除
	public void RemoveEnemy()
	{
		m_finish = true;
		foreach(var enemy in m_spawnedEnemy)
		{
			Destroy(enemy);
		}
	}
}
