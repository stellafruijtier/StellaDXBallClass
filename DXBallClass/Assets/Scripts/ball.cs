using UnityEngine;

public class ball : MonoBehaviour
{
    Rigidbody2D rb;
    public float speed;
    public Vector2 direction;

    public int brickCount = 0;
    public scoreManager score;


    private AudioManager audioManager;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        direction = Vector2.one.normalized;
        score = GameObject.FindGameObjectWithTag("logic").GetComponent<scoreManager>();


        audioManager = GameObject.FindGameObjectWithTag("music").GetComponent<AudioManager>();
    }

    void Update()
    {
        rb.linearVelocity = direction * speed; 
    }


    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("paddle"))
            direction.y = -direction.y;
        else if (collision.gameObject.CompareTag("brick"))
        {
            direction.y = -direction.y;
            Destroy(collision.gameObject);
            brickCount++;
            Debug.Log("Brick count: " + brickCount);
            score.addScore(1);

            if (audioManager != null && audioManager.stumbleSound != null)
                audioManager.PlaySXF(audioManager.stumbleSound);
        }
        else if (collision.gameObject.CompareTag("sideWall"))
            direction.x = -direction.x;
        else if (collision.gameObject.CompareTag("bottomWall"))
        {
            Debug.Log("Game over");
            gameObject.SetActive(false);
            score.addScore(0);
        }
        else if (collision.gameObject.CompareTag("topWall"))
            direction.y = -direction.y;
    }
}
