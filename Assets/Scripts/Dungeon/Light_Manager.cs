using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// ダンジョン内の明かりを管理する
public class Light_Manager : MonoBehaviour
{
	[SerializeField] GameObject m_light;    // ダンジョン内での明かり
	[SerializeField] Dungeon_Light status;	// ダンジョン内で共有される明るさ
	[SerializeField] float m_coolTime;      // 明かりが1段階暗くなるまでの時間
	private float m_countTime;		// 時間計測用	

    // Start is called before the first frame update
    void Start()
    {
		// ライトを直前の明るさに合わせる
		m_light.GetComponent<Light2D>().intensity = status.intencity;
    }

    // Update is called once per frame
    void Update()
    {
		m_countTime += Time.deltaTime;
		if(m_countTime >= m_coolTime)
		{
			// 一定時間後に明るさを1段階下げる
			status.DecreaseIntencity();
			m_light.GetComponent<Light2D>().intensity = status.intencity;
			m_countTime = 0;
		}
    }

	// 明かりを回復させる
	public void RepairLight()
	{
		status.ResetIntencity();
		m_light.GetComponent<Light2D>().intensity = status.intencity;
	}
}
