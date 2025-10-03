using UnityEngine;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 10f;
    private Rigidbody rb;
    public AudioClip collisionSound;
    private AudioSource audioSource;
    private float score = 0f;
    public TMP_Text scoreText;
    public TMP_Text winText;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(moveX, 0, moveZ);
        rb.AddForce(movement * moveSpeed);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Collectible"))
        {
            audioSource.PlayOneShot(collisionSound);
            Destroy(other.gameObject);
            score++;
            scoreText.text = "Score: " + score;

            if (score >= 5)
            {
                winText.gameObject.SetActive(true);
                Time.timeScale = 0f; // Pause game
            }
        }
    }

}
