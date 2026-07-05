using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    float speed = 7;
    float screenHalfWidth;
    public event System.Action OnPlayerDeath;

    void Start()
    {
        float halfPlayerWidth = transform.localScale.x / 2f;
        screenHalfWidth = Camera.main.aspect * Camera.main.orthographicSize;
    }

    void Update()
    {
        float inputX = Input.GetAxisRaw("Horizontal");

#if UNITY_ANDROID || UNITY_IOS || UNITY_WEBGL
        if (Input.touchCount > 0)
        {
            Vector3 touchPosition = Camera.main.ScreenToWorldPoint(Input.GetTouch(0).position);
            if (touchPosition.x > transform.position.x)
                inputX = 1;
            else if (touchPosition.x < transform.position.x)
                inputX = -1;
        }
#endif

        float velocity = inputX * speed;
        transform.Translate(velocity * Time.deltaTime * Vector2.right);

        if (transform.position.x < -screenHalfWidth)
        {
            transform.position = new Vector2(screenHalfWidth, transform.position.y);
        }
        if (transform.position.x > screenHalfWidth)
        {
            transform.position = new Vector2(-screenHalfWidth, transform.position.y);
        }
    }

    private void OnTriggerEnter2D(Collider2D TrigCollider)
    {
        if (TrigCollider.tag == "FallingBlock")
        {
            if (OnPlayerDeath != null)
            {
                OnPlayerDeath();
            }
            Destroy(gameObject);
        }
    }
}
