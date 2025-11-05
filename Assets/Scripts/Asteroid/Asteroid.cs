using UnityEngine;

public class Asteroid : MonoBehaviour
{
    public float speed = 3f;
    private Vector3 direction;
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;

        // Lấy điểm trung tâm camera (0.5, 0.5) + thêm chút lệch ngẫu nhiên
        Vector3 target = mainCamera.ViewportToWorldPoint(
            new Vector3(0.5f + Random.Range(-0.2f, 0.2f), 0.5f + Random.Range(-0.2f, 0.2f), mainCamera.nearClipPlane)
        );
        target.z = 0;

        // Tính hướng bay
        direction = (target - transform.position).normalized;
    }

    void Update()
    {
        // Bay theo hướng đã tính
        transform.position += direction * speed * Time.deltaTime;

        // Kiểm tra nếu ra khỏi camera +10% thì hủy
        Vector3 viewportPos = mainCamera.WorldToViewportPoint(transform.position);
        if (viewportPos.x < -0.1f || viewportPos.x > 1.1f || viewportPos.y < -0.1f || viewportPos.y > 1.1f)
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.name == "Player")
        {
            Player player = other.gameObject.GetComponent<Player>();
            if (player != null)
            {
                player.gameOver(); // gọi đúng tên
            }
        }
    }
}
