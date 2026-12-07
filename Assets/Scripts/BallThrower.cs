using UnityEngine;
using UnityEngine.InputSystem;

public class BallThrower : MonoBehaviour
{

    [SerializeField] private GameObject ballPrefab; 
    [SerializeField] private Transform throwPoint;
    [SerializeField] private float throwSpeed = 15f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Mouse.current.leftButton.wasPressedThisFrame)
        {
            ThrowBall();
        }
    }


    private GameObject Spawn()
    {
        return Instantiate(ballPrefab, throwPoint.position, throwPoint.rotation);
    }

    private Vector3 Aim()
    {
        return Camera.main.transform.forward;
    }
    private void ThrowBall()
    {
        GameObject ball = Spawn();
        Rigidbody rb = ball.GetComponent<Rigidbody>();
        rb.linearVelocity = Aim() * throwSpeed;
    }
}
