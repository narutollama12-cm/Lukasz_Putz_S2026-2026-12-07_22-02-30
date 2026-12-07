using System.Collections;
using System.Collections.Generic;
using UnityEditor.Callbacks;
using UnityEngine;

public class fizyka : MonoBehaviour
{
    public float spadek =2.5f;
    public float niskiskok =2f;

    public Rigidbody2D rb;
    void Start()
    {
      
    }

    // Update is called once per frame
    void Update()
    {
       FizykaSkoku();
    }
    public void FizykaSkoku()
    {
        if (rb.velocity.y < 0 )
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (spadek - 1) * Time.deltaTime;

        }
        else if(rb.velocity.y > 0 && !Input.GetKey(KeyCode.Space))
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (niskiskok - 1) * Time.deltaTime;
        }

    }
}
