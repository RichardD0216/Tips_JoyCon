using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class GameStarter : MonoBehaviour
{
    [SerializeField]private int joycon_index=0;
    private Joycon joycon1,joycon2; //変数の宣言だけ必要
    // Start is called before the first frame update
    void Start()
    {
        // JoyconManager.Instance.InitializeJoycon(0); //index=0->Rに相当　：初期化処理を実行
        // JoyconManager.Instance.InitializeJoycon(1); //L
    }

    
    void Update()
    {
        if(JoyconManager.Instance.UpdateJoycon(0,out joycon1))
        {
            if(joycon1.GetButtonDown(Joycon.Button.DPAD_RIGHT))
            {
                SceneManager.LoadScene("Main");
            }
        }
        
    }

    // void Update()
    // {
    //     // if (JoyconManager.Instance.UpdateJoycon(0, out joycon1))
    //     // {
    //     //     if (joycon1 != null && joycon1.GetButtonDown(Joycon.Button.DPAD_RIGHT))
    //     //     {
    //     //         StartCoroutine(LoadSceneAsync("Main"));
    //     //     }
    //     // }
    //     // else
    //     // {
    //     //     Debug.LogWarning("Joycon update failed.");
    //     // }
    //     // if(Input.GetKeyDown(KeyCode.Space))
    //     // {
    //     //     SceneManager.LoadScene("Main");
    //     // }
    // }

    // private IEnumerator LoadSceneAsync(string sceneName)
    // {
    //     AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
    //     while (!asyncLoad.isDone)
    //     {
    //         yield return null;
    //     }
    // }
    
}
