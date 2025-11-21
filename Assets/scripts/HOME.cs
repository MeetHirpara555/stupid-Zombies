using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HOME : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        bgmusic bm;
        bm = FindObjectOfType<bgmusic>();
        bm.playbgmusic();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void settingbtn()
    {
        SceneManager.LoadScene("setting");
    }

    public void playbtn()
    {
        SceneManager.LoadScene("levels");
    }

}
