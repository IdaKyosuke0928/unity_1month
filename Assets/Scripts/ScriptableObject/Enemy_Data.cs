using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "New Enemy", menuName = "ScriptableObject/Create Enemy")]
public class Enemy_Data : ScriptableObject
{
	// “G‚Ì–¼‘O
	public new string name = "New Enemy";

	// “G‚ÌUŒ‚—Í
	public int attack = 0;

	// “G‚Ì‘Ì—Í
	public int hp = 0;

	// “G‚ÌŒoŒ±’l
	public int exp = 0;
}
