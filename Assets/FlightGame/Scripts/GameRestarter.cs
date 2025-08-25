using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class GameRestarter : MonoBehaviour
{
    [SerializeField]private int joycon_index=0;
    private Joycon joycon1,joycon2; //変数の宣言だけ必要
    // Start is called before the first frame update
    void Start()
    {
        // JoyconManager.Instance.InitializeJoycon(0); //index=0->Rに相当　：初期化処理を実行
        // JoyconManager.Instance.InitializeJoycon(1); //L
    }

    // Update is called once per frame
    void Update()
    {
        if(JoyconManager.Instance.UpdateJoycon(0,out joycon1))
        {
            if(joycon1.GetButtonDown(Joycon.Button.DPAD_UP))
            {
                SceneManager.LoadScene("Main");
            }
        }
    }
}
