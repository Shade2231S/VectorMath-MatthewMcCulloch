using UnityEngine;

public class Player : MonoBehaviour
{

    public Transform enemy;
    private Transform Indicator;
    public float speed = 3f;

    void Start()
    {
        Indicator = transform.Find("Indicator");
        Indicator.position = transform.position + transform.forward;

    }

    void Update()
    {
        
        transform.Translate(Vector3.forward * Input.GetAxis("Vertical") * speed * Time.deltaTime);
        Vector3.Dot(transform.forward, (enemy.position - transform.position).normalized);

    }
}


