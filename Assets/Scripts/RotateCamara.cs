using UnityEngine;

public class RotateCamara : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 30f;
        
    [SerializeField] private float horizontalInput;

    // Update is called once per frame
    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        
        this.transform.Rotate(Vector3.up,  rotationSpeed * horizontalInput * Time.deltaTime);
    }
}
