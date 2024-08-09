using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelfDestroy : MonoBehaviour
{
    public G_Manager manager;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (manager.game_flag == 0)
        {
            Destroy(gameObject);
        }
        if (manager.game_flag == 4)
        {
            Destroy(gameObject);
        }
        if (manager.game_flag == 10)
        {
            Destroy(gameObject);
        }
    }
}
