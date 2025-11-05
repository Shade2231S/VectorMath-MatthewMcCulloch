using UnityEngine;

public class NewMonoBehaviourScript1 : MonoBehaviour
{

    public Transform cube0;
    public Transform cube1;

    private void Update()
    {
        transform.position = cube0.transform.position + cube1.transform.position;
    }
}
