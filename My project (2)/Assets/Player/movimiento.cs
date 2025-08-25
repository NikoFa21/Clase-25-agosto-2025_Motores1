using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movimiento : MonoBehaviour
{
    public float speed = 5;
    public float mouseSensivity = 0f;

    private float xRotation = 0f;
    private float YRotation = 0f;

    public Transform playerCamera;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveX;
        transform.Translate(move * speed * Time.deltaTime, Space.World);

        float mouseX = Input.GetAxis("Mouse X") * mouseSensivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensivity;

        transform.Rotate(Vector3.up * mouseX);

        xRotation -= mouseX;
        xRotation = Mathf.Clamp(xRotation, 0, 0);
        YRotation -= mouseY;
        YRotation = Mathf.Clamp(- 90, YRotation, 0);
        playerCamera.localRotation = Quaternion.Euler(xRotation, YRotation, 0);
    }
}
