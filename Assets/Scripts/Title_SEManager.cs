using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Title_SEManager : MonoBehaviour
{
	[SerializeField] AudioSource m_bird;
	[SerializeField] AudioSource m_wind;

	[SerializeField] float m_coolTime;
	private float m_countTime;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
		if(!m_wind.isPlaying)
		{
			m_countTime += Time.deltaTime;
			if(m_coolTime <= m_countTime)
			{
				m_wind.Play();
				m_countTime = 0;
			}
		}
    }
}
