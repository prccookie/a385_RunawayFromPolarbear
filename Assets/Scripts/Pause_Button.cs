using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Pause_Button : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    private G_Manager manager;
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
        if (manager.game_pause)
            ButtonClick();
    }
    private void ButtonClick()
    {
        if (this.gameObject.name == "Pause_B_1")
        {
            //ステージへ
            Time.timeScale = 1;
        }
        else if (this.gameObject.name == "Pause_B_2")
        {
            //リセット
            manager.game_flag = 10;
            Time.timeScale = 1;
        }
        else if (this.gameObject.name == "Pause_B_3")
        {
            //タイトルへ
            //強制ゲームオーバー
            manager.clear = false;
            manager.game_flag = 4;
        }
        manager.game_pause = false;
    }
}
