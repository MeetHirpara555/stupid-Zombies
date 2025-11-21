using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class zombie : MonoBehaviour
{
    Animator animator;
    int c,level;
    int[] Zcount = {3,3,4,5,5,6,7,8,9,21};
    bool colli;
    // Start is called before the first frame update
    void Start()
    {
        level = PlayerPrefs.GetInt("level");
        colli = true;
        animator = GetComponent<Animator>();
        c = Zcount[level - 1];
        PlayerPrefs.SetInt("ZC", c);
    }

    // Update is called once per frame
    void Update()
    {
        
       
    }
    

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (colli)
        {
            if (collision.gameObject.tag == "bullet")
            {

                c = PlayerPrefs.GetInt("ZC");
                c--;
                PlayerPrefs.SetInt("ZC", c);
                animator.SetTrigger("isdead");

                Destroy(gameObject, 1.90f);
                colli = false;
            }
        }
    }




}
