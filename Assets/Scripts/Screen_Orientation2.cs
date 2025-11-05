using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Screen_Orientation2 : MonoBehaviour
{
    [SerializeField]
    private Screen_Orientation sc_or;
    private bool myScOri = true;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!sc_or.ScOri)
        {
            // 縦画面へ変更
            if(myScOri)
            {
                this.transform.localRotation = Quaternion.Euler(0, 0, -90);
                this.transform.localScale = new Vector3(0.75f, 0.75f, 1.0f);
                myScOri = false;
            }
        }
        else if (sc_or.ScOri)
        {
            // 横画面へ変更
            if (!myScOri)
            {
                this.transform.localRotation = Quaternion.Euler(0, 0, 0);
                this.transform.localScale = Vector3.one;
                myScOri = true;
            }
        }
    }
}
