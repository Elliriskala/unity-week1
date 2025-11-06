using UnityEngine;
using UnityEngine.InputSystem;

using TMPro;



public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;

    private int count;


    private float movementX;
    private float movementY;
    public float speed = 0;

    public TextMeshProUGUI countText;

    public GameObject winTextObject;

    public float timeLeft = 30f;
    public TextMeshProUGUI timerText;
    private bool gameOver = false;


    void Start()
    {
        winTextObject.SetActive(false);

        count = 0;
        rb = GetComponent<Rigidbody>();

        SetCountText();


    }
    private void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);

    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {

            other.gameObject.SetActive(false);
            SetCountText();

        }
        count = count + 1;

        SetCountText();



    }
    public void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();

        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void SetCountText()
    {
        countText.text = "Count: " + count.ToString();

        if (count >= 10)
        {
            winTextObject.SetActive(true);
            Destroy(GameObject.FindGameObjectWithTag("Enemy"));

        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // Destroy the current object
            Destroy(gameObject);
            // Update the winText to display "You Lose!"
            winTextObject.gameObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
        }

        if (collision.gameObject.CompareTag("Miina"))
        {
            // Destroy the current object
            Destroy(gameObject);
            // Update the winText to display "You Lose!"
            winTextObject.gameObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
        }
    }
    void Update()
    {
        // ajastin 
        if (!gameOver)
        {
            timeLeft -= Time.deltaTime;
            timerText.text = "Time: " + Mathf.Ceil(timeLeft).ToString() + "s";

            if (timeLeft <= 0)
            {
                Destroy(gameObject);
                // Update the winText to display "You Lose!"
                winTextObject.gameObject.SetActive(true);
                winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
            }
        }

        // pallo hyppää space näppäimestä
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            rb.AddForce(Vector3.up * 100f);
        }
    }
}
