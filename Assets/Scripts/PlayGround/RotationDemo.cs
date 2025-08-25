using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotationDemo : MonoBehaviour
{
    [SerializeField]private Vector3 offsetRotation;
    private Joycon joycon;
    // Start is called before the first frame update
    void Start()
    {
        JoyconManager.Instance.InitializeJoycon(0);
    }

    // Update is called once per frame
    void Update()
    {
        if(!JoyconManager.Instance.UpdateJoycon(0,out joycon))return;
        var orientation=joycon.GetVector();
        this.transform.rotation=Quaternion.Euler(offsetRotation)*orientation;

    }
}
