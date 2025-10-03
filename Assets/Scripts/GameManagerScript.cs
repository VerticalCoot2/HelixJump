using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManagerScript : MonoBehaviour
{
    public Transform player, column;
    public GameObject platformPrefab, badPlatformPrefab;

    private int badChance = 25;
    private GameObject platform;
    private float offset = 0.35f;

    void randomPlatform()
    {
        if (Random.Range(0, 100) <= badChance)
        {
            platform = badPlatformPrefab;
        }else
        {
            platform = platformPrefab;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        Cursor.visible = false;

        for(int i =-3; i < 5; i++)
        {
            int platformCount = 0;
            while(platformCount != 3)
            {
                if (Random.Range(0, 2) == 1)
                {
                    randomPlatform();
                    Instantiate(platform, column.transform.position + new Vector3(-offset, i * 2f, offset), Quaternion.Euler(-90, 0, 0), column.transform);
                    platformCount++;
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
