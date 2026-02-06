using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Shop Item", menuName = "ScriptableObject/Create ShopItem")]
public class Shop_Item : ScriptableObject
{
	// ¤•i‚Ìî•ñ
	public new string name = "New Name";
	public int price = 0;
	public Sprite icon;
}
