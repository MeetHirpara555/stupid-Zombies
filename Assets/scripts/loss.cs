using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class loss : MonoBehaviour
{
    int level;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void replaybtn()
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
