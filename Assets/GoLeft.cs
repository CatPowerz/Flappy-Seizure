using System.Threading;
using UnityEngine;

public class GoLeft : MonoBehaviour
{
    public float howmany;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position -= new Vector3(5f * Time.deltaTime, 0f, 0f);
        howmany += Time.deltaTime;
        if (howmany > 50f) {
        Destroy(this.gameObject);
        }
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 3)
        {


            Destroy(this.gameObject);
        }
    }
}
