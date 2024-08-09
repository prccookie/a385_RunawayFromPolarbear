using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class G_Manager : MonoBehaviour
{
    public string[] map;//プレー画面のオブジェクト初期配置を記録

    public int level;//難易度
    public int score;//得点
    public int Hscore;//最大記録得点
    public int Tempscore;//リセット先の得点

    public int game_flag = 0;//ゲーム開始フラグ 0:開始前（タイトル画面）、1:自動生成、2:パネル配置、3:ゲーム中、4:全滅、10:全消去、11:再生成
    public bool clear = false;//クリアフラグ
    public bool panel = false;//パネルフラグ
    public bool game_pause = false;//ポーズフラグ
    //public bool goto_title = false;//タイトル画面へ戻るフラグ
}
