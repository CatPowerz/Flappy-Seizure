using System;
using UnityEngine;

public class Instantiator : MonoBehaviour
{
    public float timer;
    public GameObject prefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (timer <= 3f)
        {
            timer += Time.deltaTime;
        }
        else
        {
            timer = 0f;
            Instantiate(prefab, new Vector3(10f, UnityEngine.Random.Range(-1f, 5f), 0f), Quaternion.identity);
        }
    }
}
