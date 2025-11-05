using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class Player : MonoBehaviour
{
    public GameObject explosionPrefab;
    public float bulletSpeed;
    public Transform Up;
    public GameObject bullet;
    public bool isNonLoopAnimation = false;
    private string currentAnim = "";
    public float moveSpeed;
    private Rigidbody2D rb;
    private Vector3 moveInput;
    public Animator PlayerAnimator;

    public GameObject gameOverPanel; // Panel hiển thị khi game over


    public GameObject winGamePanel; // Panel hiển thị khi chiến thắng

    // Start is called before the first frame update
    void Start()
    {
        gameOverPanel.SetActive(false); // Ẩn panel game over lúc bắt đầu
        winGamePanel.SetActive(false); // Ẩn panel chiến thắng lúc bắt đầu
    }

    // Update is called once per frame
    void Update()
    {
        playerController();
    }

    void playerController()
    {
        moveInput.x = Input.GetAxis("Horizontal");
        moveInput.y = Input.GetAxis("Vertical");
        transform.position += moveInput * moveSpeed * Time.deltaTime; //bỏ time vào cho mượt mà hơn
        if (Input.GetKeyDown("j"))
        {
            if (!isNonLoopAnimation)
            {
                StartCoroutine(animationAttack());
            }

        }
        animationStop();
    }


    void playingAnimation(string AnimationName) //play loop animation
    {
        if (currentAnim != AnimationName && isNonLoopAnimation == false)
        {
            currentAnim = AnimationName;
            PlayerAnimator.Play(currentAnim);

        }
    }

    void playingNonLoopAnimation(string AnimationName) //play non-loop animation
    {
        if (currentAnim != AnimationName)
        {
            currentAnim = AnimationName;
            PlayerAnimator.Play(currentAnim);

        }
    }

    IEnumerator animationAttack()
    {
        isNonLoopAnimation = true;
        playingNonLoopAnimation("PlayerAttack");
        createBullet();
        yield return new WaitForSeconds(0.5f);
        isNonLoopAnimation = false;
    }


    void createBullet()
    {
        var newBullet = Instantiate(bullet, Up.position, Quaternion.Euler(0f, 0f, 0f), null);

        var newBulletRigidbody = newBullet.GetComponent<Rigidbody2D>();
        newBulletRigidbody.velocity = new Vector2(0, 1) * bulletSpeed;
    }

    void animationStop()
    {
        playingAnimation("PlayerIdle");
    }

    public void gameOver()
    {
        GameManager.Instance.SetScore(0); // reset điểm về 0
        Time.timeScale = 0; // Tạm dừng game
        // Hiển thị panel game over
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    

    public void winGame()
    {
        GameManager.Instance.SetScore(0); // reset điểm về 0
        Time.timeScale = 0; // Tạm dừng game
        // Hiển thị panel game over
        if (winGamePanel != null)
        {
            winGamePanel.SetActive(true);
        }
    }

   
}
