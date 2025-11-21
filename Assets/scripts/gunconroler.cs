using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class gunconroler : MonoBehaviour
{
    public GameObject bulletprefab, gunGEn, b1, b2, b3, b4, b5;
    int[] Zcount = { 3 };
    int bulletcount,aa,cc,level,max,bb;
    bool resultcheck;
    LineRenderer lr;
    // Start is called before the first frame update
    void Start()
    {
       
        
        lr = GetComponent<LineRenderer>();
        bulletcount = 5;
        PlayerPrefs.SetInt("BUC",bulletcount);
        
    }

    // Update is called once per frame
    void Update()
    {
        result();
         
        Vector3 gunpos = transform.position;
        Vector3 mousepos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
      
        Vector3 offset = mousepos - gunpos;
        float angle = Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0, 0, angle);
        
        if (Input.GetMouseButtonUp(0))
        {
            aa = PlayerPrefs.GetInt("BUC");
            if (aa > 0)
            {
                firebullet();
                
            }
            
            bulletcountf();
        }
    }

    void firebullet()
    {
        bulletsound bs;
        bs = FindObjectOfType<bulletsound>();
        bs.playaudio();
        Vector2 dir = (Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position).normalized;
        GameObject bullet = Instantiate(bulletprefab, gunGEn.transform.position, Quaternion.identity);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        rb.AddForce(dir * 1100);
        
        Destroy(bullet, 4.3f);
        

    }

    void bulletcountf()
    {

        bulletcount--;
        result();
        PlayerPrefs.SetInt("BUC", bulletcount);
        if (bulletcount == 4)
        {
            Destroy(b1);
        }
        if (bulletcount == 3)
        {
            Destroy(b2);
        }
        if (bulletcount == 2)
        {
            Destroy(b3);
        }
        if (bulletcount == 1)
        {
            Destroy(b4);
        }
        if (bulletcount == 0)
        {
            Destroy(b5);
        }
        
    }

    private IEnumerator windelay()
    {
        yield return new WaitForSeconds(1.91f);

        SceneManager.LoadScene("win");
        
        

    }

    private IEnumerator lossdelay()
    {
        yield return new WaitForSeconds(3.4f);

        SceneManager.LoadScene("loss");

    }

    void result()
    {
        cc = PlayerPrefs.GetInt("BUC", 5);
        aa = PlayerPrefs.GetInt("ZC");
        if (cc == 0 && aa > 0)
        {
            StartCoroutine(lossdelay());
        }
        if (aa == 0 && cc >= 0)
        {
            StartCoroutine(windelay());
        }
    }

    void levelup()
    {
        
    }


}
