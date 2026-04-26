using UnityEngine;

public class RotateSpinner : MonoBehaviour
{
    public float speed = 300f;

    void Update()
    {
        transform.Rotate(0f, 0f, -speed * Time.deltaTime);
    }
}