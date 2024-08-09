using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Game_Button : MonoBehaviour, IPointerClickHandler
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
        if (manager.game_flag != 2) return;
        ButtonClick();
    }
    private void ButtonClick()
    {
        Time.timeScale = 1;
        manager.game_flag = 3;
    }
}
