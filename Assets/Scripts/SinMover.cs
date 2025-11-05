using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public Vector3 movement = Vector3.left;
    public float frequency = 1f;
    public float amplitude = 1f;
    private Vector3 startpos;
    void Start()
    {
        startpos = transform.position;
    }

    void Update()
    {
        transform.position = startpos + movement.normalized * Mathf.Sin(Time.time * frequency) * amplitude;

    }
}
