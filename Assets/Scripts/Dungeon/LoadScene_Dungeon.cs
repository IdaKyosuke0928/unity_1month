using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadScene_Dungeon : MonoBehaviour
{
	[SerializeField] GameObject m_fadeManager;

	private void Start()
	{
		if(!m_fadeManager)
		{
			m_fadeManager = GameObject.FindWithTag("fadeManager");
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if(other.gameObject.CompareTag("Player"))
		{
			StartCoroutine(LoadDungeon());
		}
	}

	private IEnumerator LoadDungeon()
	{
		yield return m_fadeManager.GetComponent<FadeManager_ForCity>().StartCoroutine("FadeIn");

		SceneManager.LoadScene("Scene_Dungeon");

		yield return null;
	}
}
