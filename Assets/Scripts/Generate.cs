using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UI.Image;
using UnityEngine.UIElements;

public class Generate : MonoBehaviour
{
    private G_Manager MyManager;
    int start = 0;
    int end = 59;

    int count_player = 5;
    int count_enemy = 1;
    int count_exit = 2;
    int count_wall = 5;

    List<int> numbers = new List<int>();
    int number;

    [SerializeField]
    private GameObject obj_player;
    [SerializeField]
    private GameObject obj_enemy;
    [SerializeField]
    private GameObject obj_exit;
    [SerializeField]
    private GameObject obj_wall;

    GameObject obj_Re;

    // Start is called before the first frame update
    private void Start()
    {
        MyManager = GetComponent<G_Manager>();

    }
    // Update is called once per frame
    void Update() 
    {
        if (MyManager.game_flag == 1) 
        {
            Generate_Start();
            MyManager.game_flag = 2;
        }
        if (MyManager.game_flag == 11)
        {
            Generate_Re();
            MyManager.game_flag = 2;
        }
    }
    void Generate_Start()
    {
        //難易度ごとに敵機や出口の生成数が変化する
        //さらに500点、1000点獲得ごとにも変化する
        if (MyManager.level == 0)
        {
            count_player = Random.Range(1, 6 - Mathf.Clamp((MyManager.score / 1000), 0, 2));
            count_enemy = Random.Range(1 + Mathf.Clamp((MyManager.score / 1000), 0, 2), 3 + Mathf.Clamp((MyManager.score / 1000), 0, 2));
            count_exit = 3;
            count_wall = Random.Range(5, 11 + Mathf.Clamp((MyManager.score / 500), 0, 20));
        }
        if (MyManager.level == 1)
        {
            count_player = Random.Range(3, 11 - Mathf.Clamp((MyManager.score / 500), 0, 5));
            count_enemy = Random.Range(1 + Mathf.Clamp(((MyManager.score + 500) / 1000), 0, 2), 4 + Mathf.Clamp(((MyManager.score + 500) / 1000), 0, 3));
            count_exit = 1;
            count_wall = Random.Range(5 + Mathf.Clamp((MyManager.score / 500), 0, 5), 11 + Mathf.Clamp((MyManager.score / 500), 0, 20));
        }

        //0～59までをリストに格納
        //まずはリストを初期化
        numbers = new List<int>();
        //mapも初期化
        MyManager.map = new string[60];
        for (int i = start; i <= end; i++)
        {
            numbers.Add(i);
            MyManager.map[i] = "";
        }
        Generate_Main(obj_player, count_player);
        Generate_Main(obj_enemy, count_enemy);
        Generate_Main(obj_exit, count_exit);
        Generate_Main(obj_wall, count_wall);
    }
    void Generate_Main(GameObject obj, int count)
    {
        while (count-- > 0)
        {

            number = Random.Range(0, numbers.Count);

            int ransu = numbers[number];

            MyManager.map[ransu] = obj.name;

            int POSx = ransu % 10;
            int POSy = ransu / 10;
            GameObject Inst_obj = Instantiate(obj, new Vector2(POSx, POSy), Quaternion.identity);
            Inst_obj.name = Inst_obj.name + ransu;

            SelfDestroy Script_self; //呼び出すスクリプトにあだ名をつける
            Script_self = Inst_obj.AddComponent<SelfDestroy>();//生成したプレハブに呼び出したスクリプトをアタッチする
            Script_self.manager = MyManager;

            numbers.RemoveAt(number);
        }
    }
    void Generate_Re()
    {
        MyManager.score = MyManager.Tempscore;
        for (int i = start; i <= end; i++)
        {
            if (MyManager.map[i] == "Penguin")
            {
                obj_Re = obj_player;
            }
            if (MyManager.map[i] == "Bear")
            {
                obj_Re = obj_enemy;
            }
            if (MyManager.map[i] == "Exit")
            {
                obj_Re = obj_exit;
            }
            if (MyManager.map[i] == "Wall")
            {
                obj_Re = obj_wall;
            }
            if (MyManager.map[i] != "")
            {
                int POSx = i % 10;
                int POSy = i / 10;
                GameObject Inst_obj = Instantiate(obj_Re, new Vector2(POSx, POSy), Quaternion.identity);
                Inst_obj.name = Inst_obj.name + i;
                SelfDestroy Script_self; //呼び出すスクリプトにあだ名をつける
                Script_self = Inst_obj.AddComponent<SelfDestroy>();//生成したプレハブに呼び出したスクリプトをアタッチする
                Script_self.manager = MyManager;
            }
        }
    }
}
