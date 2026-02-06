using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.SceneManagement;

// フロアを移動する階段を管理
public class Dungeon_FloorManager : MonoBehaviour
{
	[SerializeField] GameObject m_stairParent;  // 階段設置ポイント候補の親
	[SerializeField] GameObject m_downStair;	// 階段のプレハブ(下り)
	[SerializeField] GameObject m_upStair;		// 階段のプレハブ(上り)
	private List<GameObject> m_stairs = new List<GameObject>();
	private GameObject m_selectedDownStairs;    // フロアの階段(下り)
	private GameObject m_selectedUpStairs;    // フロアの階段(上り)
	[SerializeField] int m_floorSetUpStair;		// 上り階段を設置し始める階層

	[SerializeField] GameObject m_fadeManager;
	[SerializeField] GameObject m_chestSpawner;
	[SerializeField] GameObject m_enemySpawner;
	[SerializeField] Dungeon_Information m_info;    // ダンジョンのフロアを取得
	[SerializeField] GameObject m_dungeonCreator;	// 次のフロアに進むよう

    // Start is called before the first frame update
    void Start()
    {
		if(!m_dungeonCreator)
		{
			m_dungeonCreator = GameObject.FindWithTag("dungeonCreator");
		}
        if (!m_chestSpawner)
        {
			m_chestSpawner = GameObject.FindWithTag("chestSpawner");
        }
		if(!m_enemySpawner)
		{
			m_enemySpawner = GameObject.FindWithTag("enemySpawner");
		}
        SetStair();
    }

    // Update is called once per frame
    void Update()
    {
		// プレイヤーが下り階段に到着したとき
        if(m_selectedDownStairs.GetComponent<GoNextFloor>().IsArrival())
		{
			StartCoroutine(GoNextFloor());
		}

		// プレイヤーが上り階段に到着したとき
		if (m_selectedUpStairs && m_selectedUpStairs.GetComponent<GoNextFloor>().IsArrival())
		{
			StartCoroutine(ReturnCity());
		}
	}

	// 次の階層へ
	private IEnumerator GoNextFloor()
	{
		// フロア終了時のフェードイン
		m_fadeManager.GetComponent<FadeManager>().StartCoroutine("EndFade");

		// 現在のフロアの階段を削除
		RemoveStairs();

		// 現在のフロアの宝箱を削除
		m_chestSpawner.GetComponent<Dungeon_SpawnChest>().RemoveChest();

		// 現在のフロアの敵を削除
		m_enemySpawner.GetComponent<Dungeon_SpawnEnemy>().RemoveEnemy();

		// 次の階層を表示する
		m_dungeonCreator.GetComponent<Dungeon_Creator>().NextFloor();

		yield return null;
	}

	// ゲーム終了後
	private IEnumerator ReturnCity()
	{
		// フロア終了時のフェードイン
		m_fadeManager.GetComponent<FadeManager>().StartCoroutine("EndFade");

		SceneManager.LoadScene("Scene_City");

		yield return null;
	}

	// 階段を設置する
	private void SetStair()
	{
		// 階段の設置ポイントの候補をリスト化
		foreach (Transform stair in m_stairParent.transform)
		{
			m_stairs.Add(stair.gameObject);
		}

		int random = UnityEngine.Random.Range(0, m_stairs.Count);
		// 下り階段を設定
		m_selectedDownStairs = Instantiate(m_downStair, m_stairs[random].transform.position, Quaternion.identity);

		if(m_info.GetFloor() >= m_floorSetUpStair)
		{
			// 下に降りる階段の場所を除外
			m_stairs.Remove(m_stairs[random]);
			// 街に戻る階段を抽選 -> 設置
			random = UnityEngine.Random.Range(0, m_stairs.Count);
			m_selectedUpStairs = Instantiate(m_upStair, m_stairs[random].transform.position, Quaternion.identity);
		}
	}

	// 次のフロアに進む前に階段を削除する
	private void RemoveStairs()
	{
		Destroy(m_selectedDownStairs);
		Destroy(m_selectedUpStairs);
	}
}
