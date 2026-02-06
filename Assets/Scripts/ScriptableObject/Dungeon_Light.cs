using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Light", menuName = "ScriptableObject/Create Light")]

public class Dungeon_Light : ScriptableObject
{
	// ライトの明るさの最大値と最小値
	[SerializeField] float maxIntencity = 1.0f;	
	[SerializeField] float minIntencity = 0.1f;

	public float intencity = 0;	// 実際に使用する値

	// 明るさを下げる
	public void DecreaseIntencity()
	{
		// 真っ暗にならないようにする
		if(intencity > minIntencity)
		{
			intencity = intencity - 0.1f;
		}
	}

	// 明るさを回復する
	public void ResetIntencity()
	{
		intencity = maxIntencity;
	}
}
