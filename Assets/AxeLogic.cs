using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AxeLogic : MonoBehaviour
{
    public Toss skryptAxe;
    void Start()
    {
        skryptAxe = GameObject.FindGameObjectWithTag("Player").GetComponent<Toss>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Debug.Log("oho");

             
    
         skryptAxe.rbAxe.velocity = Vector2.zero;
         skryptAxe.rbAxe.angularVelocity = 0f;
         skryptAxe.rbAxe.transform.rotation = Quaternion.identity; 

        }

        
        
    }
}
