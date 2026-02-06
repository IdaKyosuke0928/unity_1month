using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "ScriptableObject/Create CarpenterItem")]
public class Carpenter_Item : ScriptableObject
{
	public int price = 0;   // 強化に必要なお金

	// 強化に必要な素材（3つまで）
	public List<Test_Item> materialList = new List<Test_Item>();

	// 施設の説明
	public string explain = "製作可能な武器レベルの上限"; 

	// アップグレード対象の施設
	public enum Facility
	{
		Shop,
		BlackSmith,
	}

	public Facility facility = Facility.Shop;
}
