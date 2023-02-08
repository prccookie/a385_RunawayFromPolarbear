using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrivacyButtonControll : MonoBehaviour
{
    public void pushPrivacyPolicy()
    {
        Application.OpenURL("https://garhisdgs.com/privacy.html");
    }
}
