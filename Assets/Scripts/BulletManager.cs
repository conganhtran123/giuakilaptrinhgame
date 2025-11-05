using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletManager : MonoBehaviour
{
    //public GameObject explosionPrefab;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(destroyBullet());
    }

    IEnumerator destroyBullet()
    {
        yield return new WaitForSeconds(2f);
        Destroy(this.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.gameObject.tag == ("Asteroid"))
        { 
            //if (explosionPrefab != null)
            //{
            //    Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            //}
            
            Destroy(gameObject); // Hủy đạn khi trúng asteroid
            Destroy(collision.gameObject); // Hủy asteroid khi trúng đạn

        }
    }

}
