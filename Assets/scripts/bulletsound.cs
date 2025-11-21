using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bulletsound : MonoBehaviour
{
    AudioSource audio;
    float vol;
    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad(this.gameObject);
        audio = GetComponent<AudioSource>();
        
    }

    // Update is called once per frame
    void Update()
    {
        vol = PlayerPrefs.GetFloat("VOL", 1);
        audio.volume = vol;
    }

    public void playaudio()
    {
        audio.Play();
    }
}
