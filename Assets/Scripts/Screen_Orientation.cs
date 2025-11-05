using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Screen_Orientation : MonoBehaviour, IPointerClickHandler
{
    public bool ScOri = true;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void OnPointerClick(PointerEventData pointerData)
    {
        if (ScOri)
        {
            ScOri = false;
            Camera.main.orthographicSize = 7.33f;
            Camera.main.transform.position = new Vector3(6.0f, 2.5f, -10.0f);
            Camera.main.transform.rotation = Quaternion.Euler(0,0,90);
            Screen.orientation = ScreenOrientation.Portrait; // 縦画面に固定
        }
        else if (!ScOri)
        {
            ScOri = true;
            Camera.main.orthographicSize = 5.5f;
            Camera.main.transform.position = new Vector3(6.0f, 2.5f, -10.0f);
            Camera.main.transform.rotation = Quaternion.identity;
            Screen.orientation = ScreenOrientation.LandscapeLeft; // 横画面に固定
        }
    }
}
