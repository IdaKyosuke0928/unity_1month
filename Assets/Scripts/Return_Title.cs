using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Return_Title : MonoBehaviour
{
	[SerializeField] GameObject m_checkBoard;   // タイトルに戻るか確認する画面
	[SerializeField] GameObject m_fadeManager;

    // Start is called before the first frame update
    void Start()
    {
        m_checkBoard.SetActive(false);
		if(!m_fadeManager)
		{
			m_fadeManager = GameObject.FindWithTag("fadeManager");
		}
    }

    // Update is called once per frame
    void Update()
    {
        
    }

	public void Agree()
	{
		StartCoroutine(LoadTitle());
	}

	public void Cancel()
	{
		m_checkBoard.SetActive(false);
	}
	private void OnCollisionEnter2D(Collision2D other)
	{
		if(other.gameObject.CompareTag("Player"))
		{
			m_checkBoard.SetActive(true);
		}
	}

	private void OnCollisionExit2D(Collision2D other)
	{
		if (other.gameObject.CompareTag("Player"))
		{
			if(m_checkBoard.activeSelf)
			{
				m_checkBoard.SetActive(false);
			}
		}
	}

	private IEnumerator LoadTitle()
	{
		yield return m_fadeManager.GetComponent<FadeManager_ForCity>().StartCoroutine("FadeIn");

		SceneManager.LoadScene("Scene_Title");
	}
}
