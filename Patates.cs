using System;
using UnityEngine;

public class Patates : MonoBehaviour
{
    DateTime OlusmaZamani;
    public int YokOlmaSuresi = 3;

    void Start()
    {
        OlusmaZamani = DateTime.Now;
    }
   
    void Update()
    {
        if (DateTime.Now > OlusmaZamani.AddSeconds(YokOlmaSuresi))
        {
            Destroy(this.gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.tag=="kostebek")
        {
            Destroy(collision.collider.gameObject);
        }
    }
}

