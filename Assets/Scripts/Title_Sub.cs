using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Title_Sub : MonoBehaviour
{
    [SerializeField]
    private Title TitleManager;

    Vector3 myPostion;
    RectTransform AncPostion;

    private string myname;
    private int gamenNO;

    // Start is called before the first frame update
    void Start()
    {
        myPostion = this.transform.position;
        AncPostion = GetComponent<RectTransform>();
        myname = this.gameObject.name;
        if (myname == "Title")
        {
            gamenNO = 1;
        }
        if (myname == "HowToPlay")
        {
            gamenNO = 3;
        }
        if (myname == "ScoreReset")
        {
            gamenNO = 5;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (TitleManager.gamenNO == gamenNO)
        {
            AncPostion.anchoredPosition = new Vector3(TitleManager.pageNO * -1600, 0 ,0);
        }
        else
        {
            transform.position = myPostion;
        }
    }
}
