using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using TMPro;

public class Driver : MonoBehaviour
{
    [SerializeField] float steering_speed = 0.5f;
    [SerializeField] float vehicle_speed = 5.0f;
    [SerializeField] float current_speed = 0.05f;
    [SerializeField] float boost_speed = 10.0f;

    [SerializeField] TMP_Text boost_text;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boost_text.gameObject.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Boost"))
        {
            current_speed = boost_speed;
            boost_text.gameObject.SetActive(true);
            Destroy(collision.gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        current_speed = vehicle_speed;
        boost_text.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        float steer = 0.0f;
        float move = 0.0f;

        if (Keyboard.current.upArrowKey.isPressed)
        {
            move = 1.0f;
        }
        else if (Keyboard.current.downArrowKey.isPressed)
        {
            move = -1.0f;
        }
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            steer = -1.0f;
        }
        else if (Keyboard.current.leftArrowKey.isPressed)
        {
            steer = 1.0f;
        }
        transform.Rotate(0, 0, steer * steering_speed * Time.deltaTime);
        transform.Translate(0, move * current_speed * Time.deltaTime, 0);
    }
}
