using UnityEngine;

public class Rotator : MonoBehaviour
{

    public float rotationSpeed = 6f;
    
   
   
    void Update()
    {
        transform.Rotate(0f, rotationSpeed, 0f);
    }
}
