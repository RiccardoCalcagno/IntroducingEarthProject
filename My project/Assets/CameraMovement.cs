using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Camera mycam = GetComponent<Camera>();

        var inputX = Input.GetAxis("Horizontal");
        var inputZ = Input.GetAxis("Vertical");


        transform.Rotate(new Vector3(-20f* inputZ * Time.deltaTime, 20f * inputX * Time.deltaTime, 0f));

        var rotation1 = transform.rotation.eulerAngles;

        rotation1.z = 0f;

        transform.SetPositionAndRotation(transform.position, Quaternion.Euler(rotation1));
    }
}
