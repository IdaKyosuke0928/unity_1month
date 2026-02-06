using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UniRx.Triggers;
using System;
using UnityEngine.UIElements;

public class Player_Move_City : MonoBehaviour
{
	private Rigidbody2D m_rb;
	private Animator m_anim;
	private SpriteRenderer m_spriteRenderer;

	[SerializeField] float m_moveSpeed = 4.0f;    // 移動速度
	[SerializeField] GameObject m_playerCam;
	[SerializeField] GameObject m_inventory;    // インベントリUI
	[SerializeField] GameObject m_playerUi;     // プレイヤーのUi
	[SerializeField] GameObject m_shopManager;  // ショップ画面を開いているか
	[SerializeField] GameObject m_blackSmith;	// 鍛冶屋を開いているか
	[SerializeField] GameObject m_carpenter;	// 大工を開いているか
	[SerializeField] GameObject m_stash;    // アイテムボックスを開いているか
	[SerializeField] GameObject m_fadeManager;

	// キーの入力を取得
	private float m_inputX;
	private float m_inputY;

	// 移動方向
	private Vector2 m_moveDir;

	// フラグ
	private bool m_isOpenInventory; // インベントリが開いているか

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
		if(!m_shopManager)
		{
			m_shopManager = GameObject.FindWithTag("shopManager");
		}
		if (!m_stash)
		{
			m_stash = GameObject.FindWithTag("stashBox").transform.GetChild(0).gameObject;
		}
		if(!m_blackSmith)
		{
			m_blackSmith = GameObject.FindWithTag("blackSmith");
		}
		if(!m_carpenter)
		{
			m_carpenter = GameObject.FindWithTag("carpenter");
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
		m_inventory.SetActive(false);   // 最初はインベントリを閉じておく
		m_isOpenInventory = false;


		// ---- UniRx ----
		ObservableStateMachineTrigger trigger =
			m_anim.GetBehaviour<ObservableStateMachineTrigger>();

		// Stateの開始イベント
		IDisposable enterState = trigger
			.OnStateEnterAsObservable()
			.Subscribe(onStateInfo =>
			{
				AnimatorStateInfo info = onStateInfo.StateInfo;


			}).AddTo(this);

		// Stateの終了イベント
		IDisposable exitState = trigger
			.OnStateExitAsObservable()
			.Subscribe(onStateInfo =>
			{
				AnimatorStateInfo info = onStateInfo.StateInfo;


			}).AddTo(this);
	}

	// Update is called once per frame
	void Update()
	{
		// ---- 移動 ----
		if (!m_isOpenInventory && !m_fadeManager.GetComponent<FadeManager_ForCity>().IsFade())
		{
			// インベントリを開いていない && フェード中でない
			Move();
		}
		else
		{
			// アニメーションと動きをその場で止める
			m_moveDir = Vector2.zero;
			m_rb.velocity = m_moveDir;
		}

		// ---- アニメーション ----
		Animation();

		// ---- インベントリ操作 ----
		Inventory();
	}

	// 移動に関する関数
	private void Move()
	{
		m_inputX = Input.GetAxisRaw("Horizontal");
		m_inputY = Input.GetAxisRaw("Vertical");

		m_moveDir = new Vector2(m_inputX, m_inputY).normalized;
		m_rb.velocity = m_moveDir * m_moveSpeed;

		m_playerCam.transform.position = new Vector3(transform.position.x, transform.position.y, -10);
	}

	// アニメーションを管理する
	private void Animation()
	{
		// 移動していたらアニメーション
		if (m_moveDir != Vector2.zero)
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

	// インベントリ操作
	private void Inventory()
	{
		// ショップ画面が開いていないとき && アイテムボックスを開いていない && Tabが押された時
		if (
			!m_shopManager.GetComponent<Shop_Manager>().IsShopping() &&
			!m_stash.GetComponent<StashBox_Move>().IsOpen() &&
			!m_blackSmith.GetComponent<Shop_BlackSmith>().IsOpen() &&
			!m_carpenter.GetComponent<Shop_Carpenter>().IsOpen() &&
			Input.GetKeyDown("tab")
		)
		{
			if (!m_isOpenInventory)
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

	// カメラをプレイヤーに合わせる(フェード用)
	public void MoveCam()
	{
		m_playerCam.transform.position = new Vector3(transform.position.x, transform.position.y, -10);
	}
}
