using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bgmusic : MonoBehaviour
{
    AudioSource ad;
    float vol;
    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad(this.gameObject);
        ad = GetComponent<AudioSource>();
        

    }

    // Update is called once per frame
    void Update()
    {
        vol = PlayerPrefs.GetFloat("VOL", 1);
        ad.volume = vol;
    }

    public void playbgmusic()
    {
        ad.Play();
    }
}
