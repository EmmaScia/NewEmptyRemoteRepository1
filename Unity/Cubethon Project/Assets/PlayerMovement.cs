using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Start is called before the first frame update
    public Rigidbody Rb;
    
    // Update is called once per frame
    void FixedUpdate()
    {
        Rb.AddForce(0, 0, 2000 * Time.deltaTime);
    }
}
