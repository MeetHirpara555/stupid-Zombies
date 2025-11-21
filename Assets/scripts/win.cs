using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class win : MonoBehaviour
{

    int level,max,bulletcount,star;
    public GameObject s1,s2,s3;
    
    // Start is called before the first frame update
    void Start()
    {
        level = PlayerPrefs.GetInt("level");
        max = PlayerPrefs.GetInt("max");
        bulletcount = PlayerPrefs.GetInt("BUC");
        star = PlayerPrefs.GetInt("star_l"+level,0);
        
        
        if (bulletcount > 2)
        {
            s1.SetActive(true);
            s2.SetActive(true);
            s3.SetActive(true);
            if(star < 3)
            {
                PlayerPrefs.SetInt("star_l" + level, 3);
            }
            
        }
        if (bulletcount == 2)
        {
            s1.SetActive(true) ;
            s2.SetActive(true) ;

            if(star < 2)
            {
                PlayerPrefs.SetInt("star_l" + level, 2);
            }
            
        }

        if(bulletcount < 2)
        {
            s1.SetActive(true) ;
            if (star < 1)
            {
                PlayerPrefs.SetInt("star_l" + level, 1);
            }
        }

        if (level != 10)
        {
            PlayerPrefs.SetInt("level", level + 1);
        }

        if (level > max)
        {
            PlayerPrefs.SetInt("max", level);
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void nextbtn()
    {
        level = PlayerPrefs.GetInt("level");
        string aa = "Lev" + level;
        
        SceneManager.LoadScene(aa);
    }
    public void homebtn()
    {
        SceneManager.LoadScene("home");
    }

    
}
