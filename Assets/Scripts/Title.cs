using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Title : MonoBehaviour
{
    private G_Manager myManager;

    //ハイスコア
    [SerializeField]
    private GameObject TextSc_e;
    [SerializeField]
    private GameObject TextSc_h;

    private TextMeshProUGUI TXSc_e;
    private TextMeshProUGUI TXSc_h;

    int highscore_e;
    int highscore_h;

    [System.NonSerialized]
    public int gamenNO = 1; //1:タイトル画面基本、3:あそびかた表示画面、0:メインゲーム画面、5:ハイスコア消去画面
    [System.NonSerialized]
    public int pageNO = 0; //Title_Sub用
    [System.NonSerialized]
    public int level;//ゲーム難易度、メインゲームへ送る変数

    private static int AdsCount_sta = 0;//動画広告用カウント、Staticで保持
    [System.NonSerialized]
    public bool Ads_Mobvie;//動画広告用boolカウント

    // Start is called before the first frame update
    void Start()
    {
        myManager = GetComponent<G_Manager>();
        TXSc_e = TextSc_e.GetComponent<TextMeshProUGUI>();
        TXSc_h = TextSc_h.GetComponent<TextMeshProUGUI>();

        //highscore1 = PlayerPrefs.GetInt("HIGHSCORE_" + level + "_1", 0);
        Debug.Log(Screen.height+","+ Screen.width+","+Screen.height/ (float)Screen.width);
        Application.targetFrameRate = 30;
        ScoreDisp();
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void SceneToMain()
    {
        //変数levelとHscoreの値を送ってシーン遷移
        // データを渡す処理
        myManager.level = level;
        if (level == 0)
            myManager.Hscore = highscore_e;
        if (level == 1)
            myManager.Hscore = highscore_h;
        AdsCount_sta++;
        myManager.game_flag = 1;
        //Manager.AdsCount = AdsCount + 1;
    }
    public void ScoreReset()
    {
        PlayerPrefs.SetInt("HIGHSCORE_E", 0);
        PlayerPrefs.SetInt("HIGHSCORE_H", 0);
        highscore_e = 0;
        highscore_h = 0;
    }
    public void ScoreDisp()
    {
        Debug.Log("AdsCount_sta = " + AdsCount_sta);

        highscore_e = PlayerPrefs.GetInt("HIGHSCORE_E", 0);
        highscore_h = PlayerPrefs.GetInt("HIGHSCORE_H", 0);

        TXSc_e.text = string.Format("{0}", highscore_e);
        TXSc_h.text = string.Format("{0}", highscore_h);

        if (AdsCount_sta >= 5)
        {
            AdsCount_sta = 0;
            Ads_Mobvie = true;
        }
    }
}
