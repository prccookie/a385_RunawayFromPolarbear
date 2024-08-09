using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class Title_Button : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    private Title TitleManager;
    //[SerializeField]
    //private Manager manager;

    private string myname;
    private string mynameNO1;
    private string mynameNO2;
    private int gamenNO;

    private Image myRenderer;

    // Start is called before the first frame update
    void Start()
    {
        myname = this.gameObject.name;
        mynameNO1 = myname.Substring(0, 1);
        gamenNO = int.Parse(mynameNO1);
        mynameNO2 = myname.Substring(2, 1);

        myRenderer = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        //if (TitleManager.gamenNO == gamenNO)
        //    myRenderer.color = Color.white;
        //else if (TitleManager.gamenNO != gamenNO)
        //    myRenderer.color = Color.clear;
    }

    public void OnPointerClick(PointerEventData pointerData)
    {
        if (TitleManager.gamenNO != gamenNO) return;
        ButtonClick();
    }

    private void ButtonClick()
    {
        //もどるボタン
        if (mynameNO2 == "R")
        {
            TitleManager.gamenNO = 1;
            TitleManager.pageNO = 0;
        }
        //あそびかたボタン
        else if (mynameNO2 == "3")
        {
            TitleManager.gamenNO = 3;
        }
        //ページ増減ボタン
        else if (mynameNO2 == "U")
        {
            TitleManager.pageNO++;
        }
        else if (mynameNO2 == "D")
        {
            TitleManager.pageNO--;
        }
        //難易度決定ボタン
        else if (mynameNO2 == "E")
        {
            TitleManager.level = 0;
            TitleManager.gamenNO = 0;
            TitleManager.SceneToMain();
        }
        else if (mynameNO2 == "H")
        {
            TitleManager.level = 1;
            TitleManager.gamenNO = 0;
            TitleManager.SceneToMain();
        }
        //スコアリセットボタン
        else if (mynameNO2 == "S")
        {
            TitleManager.gamenNO = 5;
        }
        else if (mynameNO2 == "Z")
        {
            TitleManager.ScoreReset();
            TitleManager.gamenNO = 1;
            TitleManager.pageNO = 0;
        }
    }
}
