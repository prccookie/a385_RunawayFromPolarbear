using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Game_Arrow : MonoBehaviour
{
    private Vector2 offset;
    private bool isDragging = false;

    private bool flag = false;

    public int Arrow;//矢印の向き//0:上、1:右、2:下、3左
    private Vector2 myPos;//初期位置
    private int PosX = -1;
    private int PosY = -1;

    [SerializeField]
    private G_Manager manager;
    // Start is called before the first frame update
    void Start()
    {
        myPos = this.transform.position;
        if (this.gameObject.name == "Panel_U")
            Arrow = 0;
        if (this.gameObject.name == "Panel_R")
            Arrow = 1;
        if (this.gameObject.name == "Panel_D")
            Arrow = 2;
        if (this.gameObject.name == "Panel_L")
            Arrow = 3;
    }

    // Update is called once per frame
    void Update()
    {
        if (manager.game_flag == 2)
        {
            flag = true;
        }
        else if (manager.game_flag == 4)
        {
            transform.position = myPos;
        }
        else if (manager.game_flag == 0)
        {
            transform.position = myPos;
        }
        else if (manager.game_flag == 10)
        {
            transform.position = myPos;
        }
        else
        {
            flag = false;
            isDragging = false;
        }
    }
    void OnMouseDown()
    {
        if (flag)
        {
            //transform.position = (Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 mousePosition = (Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition);
            offset = (Vector2)transform.position - mousePosition;
            isDragging = true;
        }
        else
            isDragging = false;
    }
    private void OnMouseDrag()
    {
        if (isDragging)
        {
            //transform.position = (Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 mousePosition = (Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition);
            transform.position = mousePosition + offset;
            
            float clampedPosX = Mathf.Clamp(transform.position.x, -20.0f, 20.0f);
            float clampedPosY = Mathf.Clamp(transform.position.y, -10.0f, 10.0f);
            PosX = (int)Mathf.Round(clampedPosX);
            PosY = (int)Mathf.Round(clampedPosY);
            if (PosX >= 0 && PosX <= 9 && PosY >= 0 && PosY <= 5)
            {
                transform.position = new Vector2(PosX, PosY);
            }
            else
                transform.position = new Vector2(clampedPosX, clampedPosY);
        }
    }
    void OnMouseUp()
    {
        if (!(PosX >= 0 && PosX <= 9 && PosY >= 0 && PosY <= 5))
            transform.position = myPos;
        else if (manager.map[PosY * 10 + PosX] != "")
            transform.position = myPos;
        isDragging = false;

        manager.panel = true;
    }
}
