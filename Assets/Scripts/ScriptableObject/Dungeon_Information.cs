using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Info", menuName = "ScriptableObject/Dungeon Information")]
public class Dungeon_Information : ScriptableObject
{
	[SerializeField] int floor = 0;

	// ダンジョンのフロアを加算
	public void AddFloor()
	{
		floor++;
	}

	// ダンジョンのフロアを取得
	public int GetFloor()
	{
		return floor;
	}

	// ダンジョンのフロアをリセット
	public void ResetFloor()
	{
		floor = 0;
	}
}
