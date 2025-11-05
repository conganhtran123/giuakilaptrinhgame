using UnityEngine;

public class Star : MonoBehaviour
{
    public int scoreValue = 1; // số điểm khi ăn sao

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == ("Player"))
        {
            // Cộng điểm cho Player thông qua GameManager
            GameManager.Instance.AddScore(scoreValue);

            // Hủy ngôi sao sau khi ăn
            Destroy(gameObject);
        }
    }
}

