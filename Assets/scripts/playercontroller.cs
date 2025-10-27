using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Player controller using legacy Input Manager
/// 旧 Input Manager を使用したプレイヤーコントローラー（改善版）
/// </summary>
public class playercontroller : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float speed = 6.0f;
    [SerializeField] private float rotationSpeed = 270f;

    [Header("References")]
    private GameObject gameManager;

    private void Start()
    {
        // ゲームマネージャーの参照を取得
        gameManager = GameObject.Find("gamemanager");

        if (gameManager == null)
        {
            Debug.LogWarning("GameManager not found! Score calculation may not work.");
        }
    }

    private void Update()
    {
        // プレイヤーを回転させる
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0, Space.World);

        // 移動処理（旧 Input Manager）
        HandleMovementLegacy();

        // 落下判定
        CheckFallCondition();
    }

    /// <summary>
    /// 旧 Input Manager を使用した移動処理
    /// </summary>
    private void HandleMovementLegacy()
    {
        // 矢印キーまたは WASD での移動
        float horizontal = Input.GetAxisRaw("Horizontal"); // A/D または 左/右矢印
        float vertical = Input.GetAxisRaw("Vertical");     // W/S または 上/下矢印

        if (horizontal != 0 || vertical != 0)
        {
            // X軸（左右）の移動
            float moveX = horizontal * speed * Time.deltaTime;

            // Z軸（前後）の移動
            float moveZ = vertical * speed * Time.deltaTime;

            // 移動を適用
            Vector3 movement = new Vector3(moveX, 0, moveZ);
            transform.position += movement;
        }
    }

    /// <summary>
    /// プレイヤーが落下したかをチェック
    /// </summary>
    private void CheckFallCondition()
    {
        if (transform.position.y < -5)
        {
            // スコアを保存
            if (gameManager != null)
            {
                var scoreCalc = gameManager.GetComponent<scorecalculator>();
                if (scoreCalc != null)
                {
                    PlayerPrefs.SetFloat("score", scoreCalc.score);
                    PlayerPrefs.Save(); // 確実に保存
                }
                else
                {
                    Debug.LogError("scorecalculator component not found on gamemanager!");
                }
            }

            // ゲームオーバーシーンへ遷移
            SceneManager.LoadScene("GameOverScene");
        }
    }

    /// <summary>
    /// デバッグ用：速度を変更
    /// </summary>
    public void SetSpeed(float newSpeed)
    {
        speed = Mathf.Max(0, newSpeed);
    }
}
