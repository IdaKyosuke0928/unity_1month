using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Shop List", menuName = "ScriptableObject/Create ShopList")]
public class Shop_List : ScriptableObject
{
	// ¤•i‚ÌƒŠƒXƒg
	[SerializeField] List<Test_Item> itemList = new List<Test_Item>();

	public List<Test_Item> ItemList()
	{
		return itemList;
	}
}
