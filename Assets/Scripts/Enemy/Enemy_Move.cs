using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UniRx.Triggers;
using System;
using Unity.VisualScripting;

// 敵の基本的な動き
public class Enemy_Move : MonoBehaviour
{
	private Rigidbody2D m_rb;
	private Animator m_anim;
	private SpriteRenderer m_spriteRenderer;
	[SerializeField] Enemy_Data Data;   // 自分の情報
	[SerializeField] GameObject PlayerDungeonStatus;	// ダンジョン内でのプレイヤーのステータス

	[SerializeField] float m_moveSpeed = 0; // 移動速度
	[SerializeField] bool m_isRush;	// 突進攻撃を行うか 
	[SerializeField] float m_attackSpeed = 0; // 攻撃速度（突進のスピード）
	[SerializeField] float m_attackCoolTime = 0;	// 攻撃硬直時間
	[SerializeField] int m_maxMoveTime = 0; // 移動時間の最大値
	[SerializeField] GameObject m_checkPlayerCol;   // プレイヤーを認識する用のコライダー
	[SerializeField] GameObject m_attackCollider;	// 攻撃可能か判定を取る用のコライダー
	private int m_hp;	// 敵の体力

	// 壁に当たった場所を判定する用コライダー
	[SerializeField] GameObject m_colUp;
	[SerializeField] GameObject m_colDown;
	[SerializeField] GameObject m_colLeft;
	[SerializeField] GameObject m_colRight;
	private List<GameObject> m_DirectionColList = new List<GameObject>();

	private Vector2 m_pastPos;  // アニメーション実行用
	private Vector2 m_playerDir;	// 攻撃用にプレイヤーの向きを覚えておく
	private GameObject m_player;    // プレイヤーを覚えておく
	private int m_attackNum;	// 攻撃のパターン数

	// 移動方向をランダムに決める用
	private Vector2 m_direction;
	private int m_moveTime; // 移動時間
	private float m_countTime = 0;  // 移動時間カウント用

	private float m_countCoolTime = 0;	// 攻撃硬直時間カウント用

	// フラグ
	private bool m_isSelect;
	private bool m_isCheckPlayer;   // プレイヤーを認識したかどうか
	private bool m_isAttack;        // 攻撃状態に入っているか
	private bool m_startAttack;     // 攻撃開始のフラグ
	private bool m_startCoolTime;	// 攻撃硬直時間のカウントを始めるフラグ
	private bool m_death;           // 死亡したか
	private bool m_finishDeathAnim; // 死亡アニメーションが終了したか
	[SerializeField] bool m_haveRunAnim = false;	// 移動アニメーションがあるか

	// 方向転換用
	private enum Direction
	{
		Up, 
		Down, 
		Left, 
		Right,

		Length,
	}
	private Direction m_colDirection;   // 衝突位置を判定する用コライダーを回す用の変数

	// Start is called before the first frame update
	void Start()
    {
		// ----初期化----
        m_rb = GetComponent<Rigidbody2D>();
		m_anim = GetComponent<Animator>();
		m_spriteRenderer = GetComponent<SpriteRenderer>();
		m_isSelect = false;
		m_isCheckPlayer = false;
		m_isAttack = false;
		m_startAttack = false;
		m_startCoolTime = false;
		m_death = false;
		m_moveTime = 0;
		m_pastPos = transform.position;
		m_colDirection = Direction.Up;
		m_player = GameObject.FindWithTag("Player");
		m_hp = Data.hp;
		m_finishDeathAnim = false;
		m_attackNum = this.GetComponent<Enemy_Attack1>().AttackNum();   // 攻撃パターンを取得

		if (!PlayerDungeonStatus)
		{
			PlayerDungeonStatus = GameObject.FindWithTag("playerDungeonStatus");
		}

		// ---- 方向判断用コライダーをリスト化 ----
		m_DirectionColList.Add(m_colUp);
		m_DirectionColList.Add(m_colDown);
		m_DirectionColList.Add(m_colLeft);
		m_DirectionColList.Add(m_colRight);

		// ---- UniRx ----
		ObservableStateMachineTrigger trigger =
			m_anim.GetBehaviour<ObservableStateMachineTrigger>();

		// Stateの開始イベント
		IDisposable enterState = trigger
			.OnStateEnterAsObservable()
			.Subscribe(onStateInfo =>
			{
				AnimatorStateInfo info = onStateInfo.StateInfo;
				switch(m_attackNum)
				{
					case 1:
						break;

					case 2:
						break;

					case 3:
						break;
				}

			}).AddTo(this);

		// Stateの終了イベント
		IDisposable exitState = trigger
			.OnStateExitAsObservable()
			.Subscribe(onStateInfo =>
			{
				AnimatorStateInfo info = onStateInfo.StateInfo;

				// 攻撃モーションの終了
				switch (m_attackNum)
				{
					case 1:
						if (info.IsName("Base Layer.Attack"))
						{
							m_startCoolTime = true;
						}
						break;

					case 2:
						if (info.IsName("Base Layer.Attack1") ||
							info.IsName("Base Layer.Attack2"))
						{
							m_startCoolTime = true;
						}
						break;

					case 3:
						if (info.IsName("Base Layer.Attack1") ||
							info.IsName("Base Layer.Attack2") ||
							info.IsName("Base Layer.Attack3"))
						{
							m_startCoolTime = true;
						}
						break;
				}
			}).AddTo(this);
	}

    // Update is called once per frame
    void Update()
    {
		if (m_death) return;

		if(!m_isCheckPlayer)
		{
			// プレイヤーを認識したか
			m_isCheckPlayer = m_checkPlayerCol.GetComponent<Collider_PlayerCheck>().IsCheck();
		}

		if(m_attackNum == 0)
		{
			// 攻撃しない敵
			// プレイヤー未認識状態の行動を続ける
			if (!m_isSelect)
			{
				SelectMove();
			}
			else
			{
				ExecuteMove();
			}
		}
		else
		{
			if(!m_isCheckPlayer)
			{
				// プレイヤー未認識状態の行動
				if (!m_isSelect)
				{
					SelectMove();
				}
				else
				{
					ExecuteMove();
				}
			}
			else
			{
				// ---- プレイヤー認識後の行動 ----
				Combat();
			}
		}

		Animation();
		// 方向転換の有無を確認
		CheckDirectionCol();
	}

	// ---- プレイヤーを認識していない状態の移動 ----
	// 行動を選択する
	private void SelectMove()
	{
		int randomX = UnityEngine.Random.Range(-1, 2);
		int randomY = UnityEngine.Random.Range(-1, 2);

		// 進行方向を決定
		m_direction = new Vector2(randomX, randomY).normalized;
		m_isSelect = true;

		// 移動時間を決定
		m_moveTime = UnityEngine.Random.Range(1, m_maxMoveTime + 1);
		m_isSelect = true;
	}

	// 選択された行動を実行する
	private void ExecuteMove()
	{
		m_countTime += Time.deltaTime;
		if(m_countTime <= m_moveTime)
		{
			m_rb.velocity = m_direction * m_moveSpeed;
		}
        else
        {
			// 移動時間を超えたら、カウントをリセットして行動を再選択
			m_countTime = 0;
			m_isSelect = false;
        }
    }

	// ---- プレイヤーを認識した状態の行動 ----
	private void Combat()
	{
		if (!m_isAttack && m_attackCollider.GetComponent<Collider_EnemyAttack>().CanAttack())
		{
			// プレイヤーを攻撃
			this.GetComponent<Enemy_Attack1>().SelectAttack();
			m_playerDir = Vector2.zero;
			m_isAttack = true;
			// 攻撃前は溜めが入る
			m_rb.velocity = Vector2.zero;
		}
		if(!m_isAttack)
		{
			Vector2 dir =((Vector2)m_player.transform.position - (Vector2)transform.position).normalized;
			// プレイヤーの追従
			m_rb.velocity = dir * m_moveSpeed;
		}
		// 攻撃
		if (m_startAttack) Attack();
		// 攻撃後の硬直時間をカウント
		if (m_startCoolTime) CountCoolTime();
	}

	// 攻撃処理
	private void Attack()
	{
		if(m_playerDir == Vector2.zero)
		{
			// 攻撃の最初に向きを取得する
			m_playerDir = ((Vector2)m_player.transform.position - (Vector2)transform.position).normalized;

			if(m_playerDir.x > 0) m_spriteRenderer.flipX = false;
			else if (m_playerDir.x < 0) m_spriteRenderer.flipX = true;
		}

		if(m_isRush)
		{
			m_rb.velocity = m_playerDir * m_attackSpeed;
			// 突進フラグをリセット
			m_isRush = false;
		}
	}

	// 攻撃硬直時間をカウントする
	private void CountCoolTime()
	{
		m_countCoolTime += Time.deltaTime;
		if(m_countCoolTime >= m_attackCoolTime)
		{
			m_countCoolTime = 0;
			m_isAttack = false;
			m_startCoolTime = false;
			// 攻撃判定を取り直すことができるようにする
			m_attackCollider.GetComponent<Collider_EnemyAttack>().ResetFlag();
		}
		transform.position = m_pastPos;
	}

	// アニメーション
	private void Animation()
	{
		if(m_haveRunAnim)
		{
			// 移動アニメーションを持っている時
			if(m_pastPos == (Vector2)transform.position)
			{
				//	idle
				m_anim.SetBool("run", false);
			}
			else
			{
				// run
				m_anim.SetBool("run", true);
			}
		}
		// 移動する方向に画像の向きを変える
		if (!m_isAttack && m_pastPos != (Vector2)transform.position)
		{
			if (m_pastPos.x > transform.position.x) m_spriteRenderer.flipX = true;
			else if (m_pastPos.x < transform.position.x) m_spriteRenderer.flipX = false;
		}
		// 1フレーム前の位置を更新
		m_pastPos = transform.position;
	}

	// ---- 方向転換 ----
	// 方向転換用のコライダーを確認する
	private void CheckDirectionCol()
	{
		foreach(var col in m_DirectionColList)
		{
			// もし当たっていたら
			if(col.GetComponent<Collider_CheckDirection>().IsHit())
			{
				TurnAfterHit(col, m_colDirection);
			}

			// 調べる向きをリセット
			m_colDirection++;
			if(m_colDirection >= Direction.Length)
			{
				m_colDirection = 0;
			}
		}
	}

	// 壁と反対方向に方向転換する
	private void TurnAfterHit(GameObject col, Direction m_dir)
	{
		switch(m_colDirection)
		{
		case Direction.Up:
		case Direction.Down:
				m_direction.y *= -1;
			break;

		case Direction.Left:
		case Direction.Right:
				m_direction.x *= -1;
				break;
		}
		// コライダーの持つフラグを折る
		col.GetComponent<Collider_CheckDirection>().ResetFlg();
	}

	// 攻撃開始フラグ（アニメーションで使用）
	private void SetStartAttack()
	{
		m_startAttack = true;
	}
	private void ResetStartAttack()
	{
		m_startAttack = false;
	}

	// 敵の状態を返す
	public bool IsDeath()
	{
		return m_finishDeathAnim;
	}

	private void OnCollisionEnter2D(Collision2D other)
	{
		if(other.gameObject.CompareTag("Player"))
		{
			PlayerDungeonStatus.GetComponent<Player_DungeonStatus>().GetHit(Data.attack);
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.gameObject.CompareTag("playerAttackCollider"))
		{
			m_hp -= PlayerDungeonStatus.GetComponent<Player_DungeonStatus>().GetAtk();

			if (m_hp <= 0)
			{
				// 死亡
				m_death = true;
				m_rb.velocity = Vector2.zero;
				this.GetComponent<CircleCollider2D>().enabled = false;	// 死亡時に当たり判定を消す
				m_anim.SetTrigger("death");
			}
			else
			{
				m_anim.SetTrigger("getHit");
			}
		}
	}

	// 突進攻撃用のフラグ(アニメーション用)
	private void SetRush()
	{
		m_isRush = true;
	}

	// 死亡アニメーションの終了(アニメーション用)
	private void FinishAnim()
	{
		m_finishDeathAnim = true;
		PlayerDungeonStatus.GetComponent<Player_DungeonStatus>().AddExp(Data.exp);
	}
}
