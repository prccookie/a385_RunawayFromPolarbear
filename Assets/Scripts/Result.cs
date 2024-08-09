using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class Result : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    private G_Manager manager;
    [SerializeField]
    private Title TitleManager;

    [SerializeField]
    private GameObject BG_gameover;
    [SerializeField]
    private GameObject BG_clear;

    [SerializeField]
    private TextMeshProUGUI TX_Result;
    [SerializeField]
    private TextMeshProUGUI TX_HighScore;
    [SerializeField]
    private TextMeshProUGUI TX_Score;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (manager.level == 0)
            TX_Result.text = "かんたん";
        if (manager.level == 1)
            TX_Result.text = "むずかしい";
        if (manager.clear)
        {
            BG_gameover.SetActive(false);
            BG_clear.SetActive(true);
        }
        else
        {
            BG_gameover.SetActive(true);
            BG_clear.SetActive(false);
        }
        TX_HighScore.text = manager.Hscore.ToString();
        TX_Score.text = manager.score.ToString();
    }
    public void OnPointerClick(PointerEventData pointerData)
    {
        if (manager.clear) 
        { 
            manager.game_flag = 1;
        }
        else
        {
            manager.game_flag = 0;
            TitleManager.gamenNO = 1;
        }
        TitleManager.ScoreDisp();
        this.gameObject.SetActive(false);
    }
}
