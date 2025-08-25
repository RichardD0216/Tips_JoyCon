using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [SerializeField]private int joycon_index=0;
    private Joycon joycon1,joycon2; //変数の宣言だけ必要
    [SerializeField] private Vector3 rotationOffset = new Vector3(90, 0, 0); // 必要な補正値
    private Quaternion correction;
    private Rigidbody rigidbody;
    private float moveInput;
    private float moveSpeed = 5f;
    private float moveInputX = 0f;  // X軸（前進）
    private float moveInputZ = 0f;  // Z軸（横移動）

    [SerializeField,Range(41f,1252.0f)]private int frequency=256; //周波数
    [SerializeField,Range(0,1)]private float amplify=0.5f; //強さ＝振幅


    // Start is called before the first frame update
    void Start()
    {
        // JoyconManager.Instance.InitializeJoycon(0); //index=0->Rに相当　：初期化処理を実行
        // JoyconManager.Instance.InitializeJoycon(1); //L
        correction = Quaternion.Euler(rotationOffset);
        rigidbody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        //joycon1
        if(JoyconManager.Instance.UpdateJoycon(0,out joycon1))
        {
            Quaternion rawRotation = joycon1.GetVector();
            this.transform.rotation = correction * rawRotation;
            Vector3 eulerAngles = this.transform.rotation.eulerAngles;
            this.transform.rotation = Quaternion.Euler(eulerAngles);


            //以下傾きに応じたプレイヤーの進行を可能とする実装

            //===================================================実装例１====================================================
            // 前方方向を決定するためにワールド座標での前ベクトルを取得
            Vector3 forwardDirection = this.transform.forward;

            // 前方向の入力値を計算（徐々に値が変化するように補間）
            float axisInput = Mathf.Clamp01(Vector3.Dot(forwardDirection, Vector3.forward));
            moveInput = Mathf.Lerp(-1f, 1f, axisInput);
            // 進行方向を使ってオブジェクトを移動
            Vector3 moveDirection = forwardDirection * moveInput * moveSpeed * Time.deltaTime;
            this.transform.position += moveDirection;
            //=============================================================================================================

            //===================================================実装例２====================================================
            // float xRotation = eulerAngles.x;

            // // Z軸（横方向）の回転を取得
            // float zRotation = eulerAngles.z;

            // // X軸の回転が一定角度以上になると逆転してしまうので、範囲を制限
            // // 通常、前進は0〜180度で、後退は180〜360度になります
            // // この範囲を調整して前進方向を強制します
            // if (xRotation > 180f) {
            //     xRotation = 360f - xRotation; // 180度を超える回転は後退方向になるので補正
            // }

            // // 進行方向が-1から1の範囲で正しく動作するように調整
            // moveInputX = Mathf.Clamp01(Mathf.Abs(Vector3.Dot(this.transform.forward, Vector3.forward))); // 進行方向（前進）

            // // Z軸の回転に基づく横方向の入力（-1から1まで）
            // moveInputZ = Mathf.Clamp01(Vector3.Dot(this.transform.forward, Vector3.right)); // 横移動

            // // スムーズに移動を補間したい場合は、以下のように補間します
            // moveInputX = Mathf.SmoothDamp(moveInputX, moveInputX, ref moveInputZ, 0.3f);

            // // X軸の前進方向とZ軸の横方向をそれぞれ独立して動かす
            // Vector3 moveDirection = this.transform.forward * moveInputX * moveSpeed * Time.deltaTime;  // 前進
            // Vector3 moveSide = this.transform.right * moveInputZ * moveSpeed * Time.deltaTime;  // 横移動

            // // 最終的に前進と横移動を合成
            // this.transform.position += moveDirection + moveSide;

            // // デバッグログ：進行方向
            // Debug.Log($"Move Input X: {moveInputX}, Move Input Z: {moveInputZ}");

            //=============================================================================================================
        }
        //joycon2
        if(JoyconManager.Instance.UpdateJoycon(1,out joycon2))
        {
            //Joycon2にさせたい処理
            float shakeCountNumber = joycon2.GetShakeCount();
            if(shakeCountNumber > 0 && shakeCountNumber % 10 ==0)
            {
                moveSpeed +=1;
                Debug.Log(shakeCountNumber);
            }
        }

        if(transform.position.z >= 150)
        {
            SceneManager.LoadScene("Goal");
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if(collision.transform.tag == "Wall")
        {
            Debug.Log("当たった");
            joycon1.SetRumble(frequency,amplify,1000);
            //this.transform.DOShakePosition(Time.deltaTime,amplify/10,frequency/100).SetLoops(1);
        }
    }

    // void OnCollisionExit(Collision collision)
    // {
    //     if(collision.transform.tag == "Wall")
    //     {
    //         Debug.Log("当たった");
    //         joycon1.SetRumble(0,0);
    //     }
    // }
}
