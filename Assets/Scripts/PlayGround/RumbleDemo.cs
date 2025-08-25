using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class RumbleDemo : MonoBehaviour
{
    [Header("General")]
    [SerializeField,Range(41f,1252.0f)]private int frequency=256; //周波数
    [SerializeField,Range(0,1)]private float amplify=0.5f; //強さ＝振幅
    [SerializeField]private int jc_index=0;

    private Joycon joycon;
    // Start is called before the first frame update
    void Start()
    {
        JoyconManager.Instance.InitializeJoycon(jc_index);
    }

    // Update is called once per frame
    void Update()
    {
        if(!JoyconManager.Instance.UpdateJoycon(jc_index,out joycon))return;

        joycon.SetRumble(frequency,amplify);

        this.transform.DOShakePosition(Time.deltaTime,amplify/10,frequency/100).SetLoops(-1);
        

    }
}
