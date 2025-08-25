using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class JoyconDemo : MonoBehaviour {
	
	private List<Joycon> joycons;

    // Values made available via Unity
    public float[] stick;
    public Vector3 gyro;
    //public Vector3 accel;
    public int jc_ind = 0;
    public Quaternion orientation;

	//private Vector3 previousAccel,lowPathValue,initialAccel;

	//private float currentFilteredAccelMagnitude;
	private int shakeCounter;
	//private bool isNotYetInitialized=true;


	//private float lastAccelValue;

	//private float lowPathFactor=0.2f;

	private float peakOfWave,valleyOfValue;
	private int maxShakeCount;

    void Start ()
    {
        gyro = new Vector3(0, 0, 0);
        //accel = new Vector3(0, 0, 0);
		maxShakeCount=UnityEngine.Random.Range(15,25);
        // get the public Joycon array attached to the JoyconManager in scene
        joycons = JoyconManager.Instance.j;
		if (joycons.Count < jc_ind+1){
			Destroy(gameObject);
		}
	}

    // Update is called once per frame
    void Update () {
		// make sure the Joycon only gets checked if attached
		if (joycons.Count > 0)
        {
			Joycon j = joycons [jc_ind];
			// GetButtonDown checks if a button has been pressed (not held)
            if (j.GetButtonDown(Joycon.Button.SHOULDER_2))
            {
				Debug.Log ("Shoulder button 2 pressed");
				// GetStick returns a 2-element vector with x/y joystick components
				Debug.Log(string.Format("Stick x: {0:N} Stick y: {1:N}",j.GetStick()[0],j.GetStick()[1]));
            
				// Joycon has no magnetometer, so it cannot accurately determine its yaw value. Joycon.Recenter allows the user to reset the yaw value.
				j.Recenter ();
			}
			// GetButtonDown checks if a button has been released
			if (j.GetButtonUp (Joycon.Button.SHOULDER_2))
			{
				Debug.Log ("Shoulder button 2 released");
			}
			// GetButtonDown checks if a button is currently down (pressed or held)
			if (j.GetButton (Joycon.Button.SHOULDER_2))
			{
				Debug.Log ("Shoulder button 2 held");
			}

			if (j.GetButtonDown (Joycon.Button.DPAD_DOWN)) {
				Debug.Log ("Rumble");

				// Rumble for 200 milliseconds, with low frequency rumble at 160 Hz and high frequency rumble at 320 Hz. For more information check:
				// https://github.com/dekuNukem/Nintendo_Switch_Reverse_Engineering/blob/master/rumble_data_table.md

				//j.SetRumble (160, 320, 0.6f, 200); //time=長さ(ms)

				// The last argument (time) in SetRumble is optional. Call it with three arguments to turn it on without telling it when to turn off.
                // (Useful for dynamically changing rumble values.)
				// Then call SetRumble(0,0,0) when you want to turn it off.
			}

            stick = j.GetStick();

            // Gyro values: x, y, z axis values (in radians per second)
            gyro = j.GetGyro();

			/*
			previousAccel=accel;
			if(accel!=Vector3.zero&&isNotYetInitialized)
			{
				initialAccel=accel;
				lowPathValue=initialAccel;
				isNotYetInitialized=false;
			}
			*/

            // Accel values:  x, y, z axis values (in Gs)
            //accel = j.GetAccel();
			
			/*
			lastAccelValue=currentFilteredAccelMagnitude;
			currentFilteredAccelMagnitude=LowPathFilter(true,accel).magnitude;
			var isPeak=DetectPeak(currentFilteredAccelMagnitude,lastAccelValue);
			if(isPeak)shakeCounter++;
			
			if(shakeCounter<=Mathf.Round(maxShakeCount/2))
			{
				//Debug.Log("amp:"+(0.3f/Mathf.Round(maxShakeCount/2))*shakeCounter);
				j.SetRumble(41f,(0.3f/Mathf.Round(maxShakeCount/2))*shakeCounter);
			}else if(shakeCounter<maxShakeCount)
			{
				//Debug.Log("amp:"+(0.6f+(0.1f/(maxShakeCount-Mathf.Round(maxShakeCount/2))*shakeCounter)));
				j.SetRumble(41f,0.6f+(0.1f/(maxShakeCount-Mathf.Round(maxShakeCount/2))*shakeCounter));
			}else if(shakeCounter>=maxShakeCount)
			{
				//Debug.Log("Bannnnn!");
				j.SetRumble(0,0,0);
			}*/
			//j.SetRumble(41f,0.3f);
			
			/*
			DrawGraph
				.Add("Accel_Filterd",currentFilteredAccelMagnitude)
				;*/
			//CountShake(ref shakeCounter,previousAccel,accel);
			//Debug.Log(accel+"/"+previousAccel+"/"+Vector3.Dot(accel,previousAccel));
			Debug.Log("Shake:"+shakeCounter);


            orientation = j.GetVector();
			if (j.GetButton(Joycon.Button.DPAD_UP)){
				gameObject.GetComponent<Renderer>().material.color = Color.red;
			} else{
				gameObject.GetComponent<Renderer>().material.color = Color.blue;
			}
            gameObject.transform.rotation =orientation;
			/*
        	var angle = transform.localEulerAngles;//オブジェクトの現在の回転
        	//座標系が違うため符号やベクトルがすこし違う
        	angle.x += -gyro.y;
        	angle.y += gyro.z;
        	angle.z += -gyro.x;
        	transform.localEulerAngles = angle;
			*/



			/*
			var delta=j.GetAccel()*Time.deltaTime;
			Debug.Log(Floor(delta,2));
			gameObject.transform.position+=Floor(delta,2);
			Debug.Log(gameObject.transform.position);
			*/
        }


    }

	/*

	/// <summary>
	/// 入力された連続データのpeakを取得する。
	/// </summary>
	/// <param name="newValue">現在のフレームの値</param>
	/// <param name="oldValue">1フレーム前の値</param>
	/// <returns></returns>
	//https://note.com/thedesignium/n/n950f9d79ba8f
	bool DetectPeak(float newValue,float oldValue)
	{
		lastStatus=bDirectionUp; //1フレーム前の上昇判定
		
		if(newValue>=oldValue) //waveが上昇
		{
			bDirectionUp=true;
			continueUpCount++;	//連続上昇フレーム数→ノイズ除去に使う。 
		}
		else //waveが減少
		{
			continueUpFormerCount=continueUpCount;
			continueUpCount=0;
			bDirectionUp=false;
		}

		if(!bDirectionUp&&lastStatus&&continueUpFormerCount>=10 && oldValue>=minValue )//&& oldValue<maxValue)) //連続上昇フレーム数が一定上（2）のピークのみ抽出。oldValue=ピークの値。これの上限下限も制限できるがいったんなしで。
		{
			peakOfWave=oldValue;
			return true;
		}else if(!lastStatus&&bDirectionUp)		//谷＝極小値判定（方向ベクトルが転換）
		{
			valleyOfValue=oldValue;
			return false;
		}

		return false;
	}

    /*
	void SetRumble(Joycon joycon,float freq,float amp,int time=0)
	{
		if(freq<41)freq=41;
		else if(freq>1252.0f)freq=1252.0f;

		var hf=(Mathf.Round(Mathf.Log(freq/10,2)*32)-96)*4;
		var lf=(Mathf.Round(Mathf.Log(freq/10,2)*32)-64);   //cf:https://github.com/dekuNukem/Nintendo_Switch_Reverse_Engineering/blob/master/rumble_data_table.md
		
		joycon.SetRumble(hf,lf,amp,time);
	}

	
	Vector3 LowPathFilter(bool smooth,Vector3 rawData)
	{
		if(smooth)
		{
			lowPathValue=Vector3.Lerp(lowPathValue,rawData,lowPathFactor);
		}else
		{
			lowPathValue=rawData;
		}

		return lowPathValue;
		
	}
	*/


}