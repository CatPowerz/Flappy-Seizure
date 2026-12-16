using System;
using UnityEngine;
using TMPro;
public class PlayerScript : MonoBehaviour
{

    public float speed;
    public int score = 0;
    public float timer;
    public float timer2;
    public TMP_Text text;
    public TMP_Text text2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        speed += 20f * Time.deltaTime;
        transform.position -= new Vector3(0f, speed * Time.deltaTime, 0f);
        if (Input.GetKeyDown(KeyCode.Space))
        {
            speed = -8f;
        }
        if (timer <= 1)
        {
            timer += Time.deltaTime;
        }
        else
        {
            timer = 0f;
            score += 1;
            text2.text = "";
      
        }
        if (timer2 <= 0.1f)
        {
            timer2 += Time.deltaTime;
        }
        else
        {
            timer2 = 0f;
            Camera.main.transform.rotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(-5f, 5f));
        }
        text.text = score.ToString();
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        text2.text = "Uh oh, you died.";
        score = 0;
        speed = 0;
        timer = 0;
        transform.position = new Vector3(-5.21f, 0f, 0f);

        foreach (GoLeft pipe in FindObjectsByType<GoLeft>(FindObjectsSortMode.None))
        {
            Destroy(pipe.gameObject);
        }

        FindFirstObjectByType<Instantiator>().timer = 0f;
    }

}
