using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class levels : MonoBehaviour
{
    public Button[] allbtn;
    int level, max,los,star;
    public GameObject[] star1,star2,star3;

    int[] aa = {1,2,3,4,5,6,7,8,9,10};

   
    // Start is called before the first frame update
    void Start()
    {
        level = PlayerPrefs.GetInt("level",1);
        max = PlayerPrefs.GetInt("max", 0);
        los = PlayerPrefs.GetInt("los");
        
        for (int i = 0; i < allbtn.Length; i++)
        {
            allbtn[i].enabled = false;
        }

        for(int i = 0; i <= max; i++)
        {
            if(i < max)
            {
                allbtn[i].GetComponentInChildren<Image>().color = Color.white;
                star = PlayerPrefs.GetInt("star_l"+aa[i]);
                if(star == 1)
                {
                    star1[i].SetActive(true);
                }
                if (star == 2)
                {
                    star1[i].SetActive(true);
                    star2[i].SetActive(true);
                }
                if(star == 3)
                {
                    star1[i].SetActive(true);
                    star2[i].SetActive(true);
                    star3[i].SetActive(true);

                }
            }
            
            allbtn[i].enabled = true;
            
            
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void levbtn(int x)
    {
        PlayerPrefs.SetInt("level", x);
        
        string aa = "Lev" + x;
        SceneManager.LoadScene(aa);
    }

    public void backbtn()
    {
        SceneManager.LoadScene("home");
    }

    
}
