using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Penguin : MonoBehaviour
{
    private float speed = 2.0f;
    private Rigidbody2D rb;
    private BoxCollider2D bc;
    private SpriteRenderer MySprite;
    //private SpriteRenderer MySprite_U;
    //private SpriteRenderer MySprite_R;
    //private SpriteRenderer MySprite_D;
    //private SpriteRenderer MySprite_L;
    private Sprite Sprite_U;
    private Sprite Sprite_R;
    private Sprite Sprite_D;
    private Sprite Sprite_L;
    public int direction;//0:上、1:右、2:下、3左
    private bool _Penguin;
    //[System.NonSerialized]
    public G_Manager manager;
    private SelfDestroy selfDestroy;

    private bool Arrow = false;//矢印パネル接触フラグ
    private int Arrow_d;//矢印方向
    private Vector2 Arrow_pos;//矢印パネル座標
    private Vector2 Arrow_dis_now;//現在フレームの矢印パネルとの距離
    private Vector2 Arrow_dis_pre;//前フレームでの矢印パネルとの距離

    private float MyPosX;//このオブジェクトのX座標
    private float MyPosY;//このオブジェクトのY座標
    private int MyPosXint;//このオブジェクトのX座標int
    private int MyPosYint;//このオブジェクトのY座標int
    // Start is called before the first frame update
    void Start()
    {
        direction = Random.Range(0, 4);
        rb = GetComponent<Rigidbody2D>();
        bc = GetComponent<BoxCollider2D>();
        MySprite = GetComponent<SpriteRenderer>();
        //MySprite_U = transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>();
        Sprite_U = transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().sprite;
        Sprite_R = transform.GetChild(1).gameObject.GetComponent<SpriteRenderer>().sprite;
        Sprite_D = transform.GetChild(2).gameObject.GetComponent<SpriteRenderer>().sprite;
        Sprite_L = transform.GetChild(3).gameObject.GetComponent<SpriteRenderer>().sprite;
        if (this.gameObject.tag == "Enemy")
        {
            speed = speed * 1;
            _Penguin = false;
        }
        else if (this.gameObject.tag == "Player")
        {
            speed = speed * 2;
            _Penguin = true;
        }
        else
        {
            speed = 0;
        }
        selfDestroy = GetComponent<SelfDestroy>();
        manager = selfDestroy.manager;
    }

    // Update is called once per frame
    void Update()
    {
        MyPosX = this.gameObject.transform.position.x;
        MyPosY = this.gameObject.transform.position.y;
        MyPosXint = Mathf.RoundToInt(MyPosX);
        MyPosYint = Mathf.RoundToInt(MyPosY);
        if (Arrow)
        {
            Arrow_dis_now = Arrow_pos - (Vector2)transform.position;
            //1フレーム前との距離を比較。1フレーム前の方が小さければ、中央を超えたと判断
            if (Arrow_dis_now.magnitude < 0.1f || Arrow_dis_now.magnitude > Arrow_dis_pre.magnitude)
            {
                float PosX = this.gameObject.transform.position.x;
                float PosY = this.gameObject.transform.position.y;
                float x = Mathf.Round(PosX);
                float y = Mathf.Round(PosY);
                //double x = Math.Round(PosX, 1, MidpointRounding.AwayFromZero);
                this.gameObject.transform.position = new Vector2(x, y);
                direction = Arrow_d;
                Arrow = false;
            }
            else
            {
                Arrow_dis_pre = Arrow_dis_now;
            }
        }
        if (direction == 0)
        { 
            rb.velocity = new Vector2(0, speed);
            bc.offset = new Vector2(0, 0.2f);
            MySprite.sprite = Sprite_U;
            this.gameObject.transform.position = new Vector2(MyPosXint, MyPosY);
        }
        if (direction == 1)
        {
            rb.velocity = new Vector2(speed, 0);
            bc.offset = new Vector2(0.2f, 0);
            MySprite.sprite = Sprite_R;
            this.gameObject.transform.position = new Vector2(MyPosX, MyPosYint);
        }
        if (direction == 2)
        { 
            rb.velocity = new Vector2(0, -speed);
            bc.offset = new Vector2(0, -0.2f);
            MySprite.sprite = Sprite_D;
            this.gameObject.transform.position = new Vector2(MyPosXint, MyPosY);
        }
        if (direction == 3)
        {
            rb.velocity = new Vector2(-speed, 0);
            bc.offset = new Vector2(-0.2f, 0);
            MySprite.sprite = Sprite_L;
            this.gameObject.transform.position = new Vector2(MyPosX, MyPosYint);
        }
        //rb.velocity.x/rb.velocity.y
    }

    //private void OnCollisionEnter2D(Collision2D collision)
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Wall")
        {
            if (!Arrow)
            {
                rb.velocity = new Vector2(0, 0);
                this.gameObject.transform.position = new Vector2(MyPosXint, MyPosYint);
                direction = (direction + 1) % 4;
            }
        }
        else if (collision.gameObject.tag == "Enemy")
        {
            if (_Penguin)
            {
                manager.score -= 1;
                Destroy(this.gameObject);
            }
            else if (!_Penguin)
            {/*
                direction = (direction + 2) % 4;
                float PosX = this.gameObject.transform.position.x;
                float PosY = this.gameObject.transform.position.y;
                float x = Mathf.Round(PosX);
                float y = Mathf.Round(PosY);
                //double x = Math.Round(PosX, 1, MidpointRounding.AwayFromZero);
                this.gameObject.transform.position = new Vector2(x, y);*/
            }
        }
        else if (collision.gameObject.tag == "Arrow")
        {
            Arrow = true;
            Arrow_pos = collision.gameObject.transform.position;
            Arrow_dis_pre = Arrow_pos - (Vector2)transform.position;
            if (collision.gameObject.name == "Panel_U")
            {
                Arrow_d = 0;
            }
            if (collision.gameObject.name == "Panel_R")
            {
                Arrow_d = 1;
            }
            if (collision.gameObject.name == "Panel_D")
            {
                Arrow_d = 2;
            }
            if (collision.gameObject.name == "Panel_L")
            {
                Arrow_d = 3;
            }
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Exit")
        {
            Vector2 a = collision.gameObject.transform.position - transform.position;
            if (a.magnitude < 0.1f)
            {
                if (_Penguin)
                {
                    manager.score += 10;
                    manager.clear = true;
                }
                else
                {
                    manager.score -= 30;
                }
                Destroy(this.gameObject);
            }
        }
        else if (collision.gameObject.tag == "Wall")
        {
            rb.velocity = new Vector2(0, 0);
            this.gameObject.transform.position = new Vector2(MyPosXint, MyPosYint);
            direction = (direction + 1) % 4;
        }
        /*
        else if (collision.gameObject.tag == "Arrow")
        {
            Vector2 a = collision.gameObject.transform.position - transform.position;
            if (a.magnitude < 0.07f)
            {
                float PosX = this.gameObject.transform.position.x;
                float PosY = this.gameObject.transform.position.y;
                if (collision.gameObject.name == "Panel_U")
                {
                    direction = 0;
                    float y = Mathf.Round(PosY);
                    this.gameObject.transform.position = new Vector2(PosX, y);
                }
                if (collision.gameObject.name == "Panel_R")
                {
                    direction = 1;
                    float x = Mathf.Round(PosX);
                    this.gameObject.transform.position = new Vector2(x, PosY);
                }
                if (collision.gameObject.name == "Panel_D")
                {
                    direction = 2;
                    float y = Mathf.Round(PosY);
                    this.gameObject.transform.position = new Vector2(PosX, y);
                }
                if (collision.gameObject.name == "Panel_L")
                {
                    direction = 3;
                    float x = Mathf.Round(PosX);
                    this.gameObject.transform.position = new Vector2(x, PosY);
                }

            }
        }*/
    }
}
