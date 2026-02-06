using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UniRx.Triggers;
using System;
using UnityEngine.UIElements;

// ダンジョン内でのプレイヤーの動き
public class Player_Move : MonoBehaviour
{
	private Rigidbody2D m_rb;
	private Animator m_anim;
	private SpriteRenderer m_spriteRenderer;

	[SerializeField] GameObject m_fadeManager;  // フェードの終了を受け取る
	[SerializeField] GameObject m_button;	// インタラクトボタンを表示する
	[SerializeField] float m_moveSpeed = 4.0f;    // 移動速度
	[SerializeField] GameObject m_playerCam;
	[SerializeField] GameObject m_inventory;    // インベントリUI
	[SerializeField] GameObject m_playerUi;     // プレイヤーのUi
	[SerializeField] GameObject m_attackCol;    // 攻撃コライダー
	[SerializeField] GameObject m_playerStatus;	// 現在のHpを受け取る
	private Vector2 m_leftColPos = new Vector2(-0.3f, 0.7f);	// 攻撃用コライダーのポジションの差分（左向き）
	private Vector2 m_rightColPos = new Vector2(0.65f, 0.7f);	// 攻撃用コライダーのポジションの差分（右向き）

	// ダメージを受けたときの処理用
	[SerializeField] float m_invincibleTime;	// 無敵時間
	[SerializeField] float m_blinkInterval;	// 点滅の間隔
	private float m_invincibleCount;    // 無敵時間のカウント
	private int m_blinkCount;	// 何回目の点滅をする予定か

	// キーの入力を取得
	private float m_inputX;
	private float m_inputY;

	// 移動方向
	private Vector2 m_moveDir;

	// フラグ
	private bool m_isAttack;    // 攻撃中か
	private bool m_getHit;		// ダメージを受けたか
	private bool m_isOpenInventory; // インベントリが開いているか
	private bool m_isDead;	// 死亡フラグ
	private bool m_isFinishedAnim;	// 死亡アニメーションの終了フラグ

	// Start is called before the first frame update
	void Start()
    {
		if (!m_playerCam)
		{
			m_playerCam = GameObject.FindWithTag("MainCamera");
		}
		if (!m_inventory)
		{
			m_inventory = GameObject.FindWithTag("inventoryUI");
		}
		if (!m_playerUi)
		{
			m_playerUi = GameObject.FindWithTag("playerUi");
		}
		if(!m_playerStatus)
		{
			m_playerStatus = GameObject.FindWithTag("playerDungeonStatus");
		}
		if(!m_fadeManager)
		{
			m_fadeManager = GameObject.FindWithTag("fadeManager");
		}

		m_rb = GetComponent<Rigidbody2D>();
		m_anim = GetComponent<Animator>();
		m_spriteRenderer = GetComponent<SpriteRenderer>();
		m_inputX = 0;
		m_inputY = 0;
		m_moveDir = Vector2.zero;
		m_isAttack = false;
		m_getHit = false;
		m_invincibleCount = 0;
		m_blinkCount = 1;
		m_inventory.SetActive(false);   // 最初はインベントリを閉じておく
		m_isOpenInventory = false;
		m_attackCol.GetComponent<BoxCollider2D>().enabled = false;	// 最初は攻撃用判定を消しておく
		m_isDead = false;	// 体力が0になったフラグ
		m_isFinishedAnim = false;
		m_button.SetActive(false);	// インタラクトボタンを隠して始める

		// ---- UniRx ----
		ObservableStateMachineTrigger trigger =
			m_anim.GetBehaviour<ObservableStateMachineTrigger>();

		// Stateの開始イベント
		IDisposable enterState = trigger
			.OnStateEnterAsObservable()
			.Subscribe(onStateInfo =>
			{
				AnimatorStateInfo info = onStateInfo.StateInfo;
				if(info.IsName("Base Layer.Attack"))
				{
					m_isAttack = true;
				}

			}).AddTo(this);

		// Stateの終了イベント
		IDisposable exitState = trigger
			.OnStateExitAsObservable()
			.Subscribe(onStateInfo =>
			{
				AnimatorStateInfo info = onStateInfo.StateInfo;
				if (info.IsName("Base Layer.Attack"))
				{
					m_isAttack = false;
				}
				if(info.IsName("Base Layer.Death"))
				{
					// 死亡アニメーションの終了
					m_isFinishedAnim = true;
				}

			}).AddTo(this);
	}

    // Update is called once per frame
    void Update()
    {
		// シーン開始時のフェードが終わるまで動けない
		if (!m_fadeManager.GetComponent<FadeManager>().FinishFade()) return;

		// ---- 死亡判定 ----
		if(m_playerStatus.GetComponent<Player_DungeonStatus>().GetCurrentHp() <= 0)
		{
			// hpが0以下になった時
			m_isDead = true;
			m_anim.SetTrigger("death");
		}

		if (m_isDead) return;

		// ---- 移動 ----
		if (!m_isOpenInventory)
		{
			Move(); // インベントリを開いていないときだけ
		}

		// ---- 攻撃を受けたときの処理 ----
		if(m_getHit)
		{
			GetHit();
		}

		// ---- アニメーション ----
		Animation();

		// ---- インベントリ操作 ----
		Inventory();
	}

	// 移動に関する関数
	private void Move()
	{
		// 左クリックで攻撃
		if (Input.GetMouseButtonDown(0))
		{
			m_anim.SetTrigger("attack");
		}

		if (!m_isAttack)
		{
			m_inputX = Input.GetAxisRaw("Horizontal");
			m_inputY = Input.GetAxisRaw("Vertical");
		}
		else
		{
			m_inputX = 0;
			m_inputY = 0;
		}

		m_moveDir = new Vector2(m_inputX, m_inputY).normalized;
		m_rb.velocity = m_moveDir * m_moveSpeed;

		m_playerCam.transform.position = new Vector3(transform.position.x, transform.position.y, -10);
	}

	// アニメーションを管理する
	private void Animation()
	{
		// 移動していたらアニメーション
		if (!m_isAttack && m_moveDir != Vector2.zero)
		{
			// 画像の左右反転
			if (m_inputX < 0) m_spriteRenderer.flipX = false;
			else if (m_inputX > 0) m_spriteRenderer.flipX = true;

			m_anim.SetBool("run", true);
		}
		else
		{
			m_anim.SetBool("run", false);
		}
	}

	private void OnCollisionStay2D(Collision2D other)
	{
		// ダメージフラグが立っていない状態で敵に当たった時
		if(!m_getHit && other.gameObject.CompareTag("Enemy"))
		{
			m_getHit = true;
		}
	}

	// 攻撃を受けた後の処理
	private void GetHit()
	{
		m_invincibleCount += Time.deltaTime;
		if(m_invincibleCount >= m_invincibleTime)
		{
			// 無敵時間の終了
			m_spriteRenderer.enabled = true;    // 最終的にプレイヤーが表示されているようにする
			m_blinkCount = 1;					// 点滅回数をリセット
			m_invincibleCount = 0;				// 点滅時間のカウントをリセット
			m_getHit = false;					// 被ダメフラグのリセット
		}
		else if(m_invincibleCount >= m_blinkInterval * m_blinkCount)
		{
			m_blinkCount++;
			// 表示状態を反転させる
			m_spriteRenderer.enabled = !m_spriteRenderer.enabled;
		}
	}

	// インベントリ操作
	private void Inventory()
	{
		if(Input.GetKeyDown("tab"))
		{
			if(!m_isOpenInventory)
			{
				// インベントリを開く
				m_inventory.SetActive(true);
				m_isOpenInventory = true;
				// ステータスUiを隠す
				m_playerUi.SetActive(false);
			}
			else
			{
				// インベントリを閉じる
				m_inventory.SetActive(false);
				m_isOpenInventory = false;
				// ステータスUiを表示する
				m_playerUi.SetActive(true);
			}
		}
	}

	// 無敵時間かどうか
	public bool IsGetHit()
	{
		return m_getHit;
	}

	public bool IsDeath()
	{
		return m_isFinishedAnim;
	}

	// 攻撃処理（アニメーションイベント用）
	private void StartAttack()
	{
		// プレイヤーの向きに応じてコライダーの場所を変える
		if(m_spriteRenderer.flipX)
		{
			// 右向き
			m_attackCol.transform.position = (Vector2)transform.position + m_rightColPos;
		}
		else
		{
			// 左向き
			m_attackCol.transform.position = (Vector2)transform.position + m_leftColPos;
		}
		m_attackCol.GetComponent<BoxCollider2D>().enabled = true;
	}
	private void EndAttack()
	{
		m_attackCol.GetComponent<BoxCollider2D>().enabled = false;
	}

	// インタラクトボタンの表示
	public void ShowButton()
	{
		m_button.SetActive(true);
	}
	// インタラクトボタンの非表示
	public void HideButton()
	{
		m_button.SetActive(false);
	}
}
