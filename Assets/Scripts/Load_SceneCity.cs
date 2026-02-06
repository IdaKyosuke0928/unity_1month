using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Load_SceneCity : MonoBehaviour
{
	[SerializeField] AudioSource m_door;    // ドアを開ける音
	[SerializeField] GameObject m_fadeManager;
	[SerializeField] GameObject m_pressAny;

	private bool m_isPress;

    // Start is called before the first frame update
    void Start()
    {
        if(!m_fadeManager)
		{
			m_fadeManager = GameObject.FindWithTag("fadeManager");
		}
		m_pressAny.SetActive(true);
		m_isPress = false;
    }

    // Update is called once per frame
    void Update()
    {
		if(Input.anyKey)
		{
			StartCoroutine(LoadCity());
		}


		if(m_isPress)
		{
			m_pressAny.SetActive(false);
		}
    }

	private IEnumerator LoadCity()
	{
		m_isPress = true;
		// ドアを開ける音
		m_door.Play();

		// フェード
		yield return m_fadeManager.GetComponent<FadeManager_ForCity>().StartCoroutine("FadeIn");

		// 少し待つ
		yield return new WaitForSeconds(2);

		// シーンをロード
		Load();
	}

	private void Load()
	{
		SceneManager.LoadScene("Scene_City");
	}
}
