using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move_SpeechBubble : MonoBehaviour
{
	[SerializeField] float m_duration;  // —h‚ê‚É‚©‚©‚éŠÔ
	[SerializeField] float m_height;	// —h‚ê‚é•
	private float m_countTime;  // ŠÔŒv‘ª—p
	private float m_posY;	// ©•ª‚ÌŠî€‚ÌˆÊ’u

    // Start is called before the first frame update
    void Start()
    {
		m_countTime = 0;
		m_posY = transform.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        m_countTime += Time.deltaTime;

		// 0 ` m_duration ‚ÌŠÔ‚ğ‰•œ‚·‚é
		float t = Mathf.PingPong(m_countTime, m_duration) / m_duration;

		float y = Mathf.Lerp(m_posY, m_posY + m_height, t);

		transform.position = new Vector2(transform.position.x, y);
    }
}
