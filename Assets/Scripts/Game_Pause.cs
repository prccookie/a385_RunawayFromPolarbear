using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Game_Pause : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    private G_Manager manager;

    [SerializeField]
    private GameObject _Pause;//ポーズ画面

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (!manager.game_pause) 
        {
            _Pause.SetActive(false);
        }
    }
    public void OnPointerClick(PointerEventData pointerData)
    {
        if (manager.game_flag == 2)
            ButtonClick();
        else if (manager.game_flag == 3)
            ButtonClick();
    }
    private void ButtonClick()
    {
        Time.timeScale = 0;
        manager.game_pause = true;
        //ポーズ画面を出す
        _Pause.SetActive(true);
    }
}
