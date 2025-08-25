using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JoyconDemoPlus : MonoBehaviour
{
    [SerializeField]private int joycon_index=0;
    private Joycon joycon1,joycon2; //変数の宣言だけ必要

    // Start is called before the first frame update
    void Start()
    {
        JoyconManager.Instance.InitializeJoycon(0); //index=0->Rに相当　：初期化処理を実行
        JoyconManager.Instance.InitializeJoycon(1); //L
    }

    // Update is called once per frame
    void Update()
    {
        //joycon1
        if(JoyconManager.Instance.UpdateJoycon(0,out joycon1))
        {
            Debug.Log(joycon1.GetShakeCount()+"/"+joycon1.GetTotalShakeCount());

            if(joycon1.GetShakeCount()>20)joycon1.ResetShakeCount();

            var accel=joycon1.GetAccel();
            if(accel.z<0)Debug.Log("おもて");
            else if(accel.z>0)Debug.Log("裏");

            this.transform.rotation=joycon1.GetVector();
            
        }

        //joycon2
        if(JoyconManager.Instance.UpdateJoycon(1,out joycon2))
        {
            //Joycon2にさせたい処理
        }
    }
}


