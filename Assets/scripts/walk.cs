using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class walk : MonoBehaviour
{
    float speed;
    bool goright,goleft;
    // Start is called before the first frame update
    void Start()
    {
        goright = true;
        goleft = false;
        speed = 0.0085f;
    }

    // Update is called once per frame
    void Update()
    {
        if(goright)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
            transform.position = new Vector2(transform.position.x + speed, transform.position.y);
        }
        if (goleft)
        {
            transform.rotation = Quaternion.Euler(0, 180, 0);
            transform.position = new Vector2(transform.position.x - speed, transform.position.y);
        }

    }

    

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "box")
        {
            goright = false;
            goleft = true;


        }

        if (collision.gameObject.tag == "boxL")
        {
            goleft = false;
            goright = true;
        }

        if (collision.gameObject.tag == "bullet")
        {
            goleft = false;
            goright = false;
        }
    }
}
