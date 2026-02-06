using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "ScriptableObject/Create BlackSmithItem")]

public class BlackSmith_Item : ScriptableObject
{
	public int price = 0;	// 強化に必要なお金

	// 強化に必要な素材（3つまで）
	public List<Test_Item> materialList = new List<Test_Item>();

	// 強化後に追加される攻撃力
	public int addAtk = 0;

	// 強化に必要な施設レベル
	public int needLv = 0;
}
