using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class setting : MonoBehaviour
{
    public Text onoff;
    float vol,last;
    public Slider volumme;
    // Start is called before the first frame update
    void Start()
    {
       
        PlayerPrefs.SetFloat("VOL", volumme.value);
        vol = PlayerPrefs.GetFloat("VOL");
        volumme.value = vol;
        if(vol > 0f)
        {
            onoff.text = "sound on";
        }
        if (vol == 0f)
        {
            onoff.text = "sound off";
        }

    }

    // Update is called once per frame
    void Update()
    {
        
        
        
        
    }

    public void soundbtnclick()
    {
        string aa = onoff.text;
        if (aa == "sound on")
        {
            last = volumme.value;
            PlayerPrefs.SetFloat("VOL", 0f);
            vol = PlayerPrefs.GetFloat("VOL");
            onoff.text = "sound off";
            volumme.value = vol;
        }

        if (aa == "sound off")
        {
            PlayerPrefs.SetFloat("VOL", last);
            vol = PlayerPrefs.GetFloat("VOL");
            onoff.text = "sound on";
            volumme.value = vol;
        }
    }

    public void backbtn()
    {
        SceneManager.LoadScene("home");
    }

    public void slider()
    {
        PlayerPrefs.SetFloat("VOL",volumme.value);
        if (volumme.value > 0f)
        {
            onoff.text = "sound on";
        }
        if(volumme.value == 0f)
        {
            onoff.text = "sound off";
        }
    }


}
