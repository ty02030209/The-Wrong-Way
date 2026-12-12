using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public Transform cameraTransform;
    private float playerSpeed = 5f;
    public AudioClip backGroundMs;
    public AudioClip song2;
    public AudioClip song3;

    public AudioClip songOne;
    private AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 direction = cameraTransform.forward;
        direction.y = 0;
        if (direction.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(direction);

        }


        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        Vector3 move = moveZ * forward + moveX * right;
        transform.position += move.normalized * playerSpeed * Mathf.Clamp01(move.magnitude) * Time.deltaTime;

    }



    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Slide1"){

        }


        if (collision.gameObject.CompareTag("Slide2"))
        {

        }

        if (collision.gameObject.CompareTag("Slide3"))
        {

        }

        
    }
}
