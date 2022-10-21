using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartScript : MonoBehaviour
{
    [SerializeField] private Transform _basePanel;
    [SerializeField] private Transform _tutorialPanel;

    // Start is called before the first frame update
    void Start()
    {
        _basePanel.gameObject.SetActive(true);
        _tutorialPanel.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }

    /// <summary>
    /// ボタン押下時処理
    /// </summary>
    /// <param name="button">自身のButtonコンポーネント</param>
    public void OnClickButton(Button button)
    {
        switch (button.name)
        {
            case "HowToButton":
                _basePanel.gameObject.SetActive(false);
                _tutorialPanel.gameObject.SetActive(true);
                break;
            case "PlayButton":
                SceneManager.LoadSceneAsync("MainScene");
                break;
            case "CloseButton":
                _basePanel.gameObject.SetActive(true);
                _tutorialPanel.gameObject.SetActive(false);
                break;
            default:
                print("click button!");
                break;
        }
    }
}
