using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Runtime.InteropServices;

public class nanashi : MonoBehaviour
{
    private G_Manager myManager;

    //public GameObject PlayerCount;
    //private TextMeshProUGUI PlayerCountText;
    [SerializeField]
    private TextMeshProUGUI TX_Score;
    [SerializeField]
    private TextMeshProUGUI TX_Level;

    private float timer = 0;
    private float timer2 = 0;

    [SerializeField]
    private GameObject _Result;//リザルト画面

    [SerializeField]
    private GameObject _Panel;//矢印パネル

    // Start is called before the first frame update
    void Start()
    {
        myManager = GetComponent<G_Manager>();
        //PlayerCountText = PlayerCount.GetComponent<TextMeshProUGUI>();
        _Result.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        TX_Score.text = myManager.score.ToString();
        //myManager.game_flag == 0のときはTitleが担当
        if (myManager.game_flag == 0)
        {
            myManager.score = 0;
            myManager.Tempscore = 0;
        }
        //myManager.game_flag == 1のときはGenerateが担当
        //myManager.game_flag == 11のときはGenerateが担当
        if (myManager.game_flag == 2)
        {
            Time.timeScale = 0;
            timer = 0;
            myManager.clear = false;
            if (myManager.level == 0)
                TX_Level.text = "かんたん";
            if (myManager.level == 1)
                TX_Level.text = "むずかしい";
            if (myManager.panel)
            {
                _Panel.SetActive(false);
                myManager.panel = false;
                _Panel.SetActive(true);
            }
        }
        if (myManager.game_flag == 3)
        {
            timer += Time.deltaTime;
            GameObject[] playerObjects = GameObject.FindGameObjectsWithTag("Player");
            //PlayerCountText.text = "Player: " + playerObjects.Length.ToString();
            //PlayerCountText.text = "Time: " + timer.ToString("F2");

            if (playerObjects.Length == 0)
            {
                //自機が0になったとき
                myManager.game_flag = 4;
                timer = 0;
            }
            if (timer >= 5)
            {
                //5秒経過したとき
                myManager.game_flag = 4;
                timer = 0;
            }
        }
        if (myManager.game_flag == 4)
        {
            //キャッシュスコアの更新
            myManager.Tempscore = myManager.score;
            //ハイスコアの更新
            if (myManager.score > myManager.Hscore)
            {
                myManager.Hscore = myManager.score;
                if (myManager.level == 0)
                    PlayerPrefs.SetInt("HIGHSCORE_E", myManager.Hscore);
                if (myManager.level == 1)
                    PlayerPrefs.SetInt("HIGHSCORE_H", myManager.Hscore);
            }
            //リザルト画面を出す
            _Result.SetActive(true);
        }
        if (myManager.game_flag == 10)
        {
            timer2 += Time.deltaTime;
            if (timer2 >= 0.1f)
            {
                //0.1秒経過したとき
                myManager.game_flag = 11;
                timer2 = 0;
            }
        }
    }
}
