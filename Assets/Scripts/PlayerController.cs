using UnityEngine;  
using System.Collections;  
  
public class PlayerController : MonoBehaviour  
{  
    public float moveSpeed = 5f;  
    public float lookSpeed = 2f;  
    public Transform cameraTransform;  
  
    void Update()  
    {  
        Move();  
        LookAround();  
    }  
  
    void Move()  
    {  
        float horizontalInput = Input.GetAxis("Horizontal");  
        float verticalInput = Input.GetAxis("Vertical");  
        Vector3 movement = new Vector3(horizontalInput, 0, verticalInput).normalized;  
        transform.Translate(movement * moveSpeed * Time.deltaTime, Space.World);  
    }  
  
    void LookAround()  
    {  
        float mouseX = Input.GetAxis("Mouse X");  
        float mouseY = Input.GetAxis("Mouse Y");  
        Vector3 cameraRotation = new Vector3(-mouseY, mouseX, 0) * lookSpeed;  
        cameraTransform.Rotate(cameraRotation);  
    }  
}