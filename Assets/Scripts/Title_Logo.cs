using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Title_Logo : MonoBehaviour
{
    private Vector3 corPos;

    private RectTransform Title_R_rect;
    private RectTransform Title_L_rect;

    [SerializeField]
    private GameObject Pos_L;
    [SerializeField]
    private GameObject Pos_R_narrow;
    [SerializeField]
    private GameObject Pos_R_wide;
    private RectTransform Pos_R_narrow_rect;
    private RectTransform Pos_R_wide_rect;
    // Start is called before the first frame update
    void Start()
    {
        Title_R_rect = GetComponent<RectTransform>();
        Title_L_rect = Pos_L.GetComponent<RectTransform>();
        Pos_R_narrow_rect = Pos_R_narrow.GetComponent<RectTransform>();
        Pos_R_wide_rect = Pos_R_wide.GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {
        corPos = Pos_R_wide_rect.localPosition - Pos_R_narrow_rect.localPosition;
        corPos.x = Mathf.Clamp(corPos.x, 0.0f, 2000.0f);
        Title_R_rect.localPosition = corPos;
        Title_L_rect.localPosition = corPos * -0.8f;
    }
}
