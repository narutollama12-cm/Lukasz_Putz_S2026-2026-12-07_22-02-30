using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class deathloguc : MonoBehaviour
{
    public Rigidbody2D rbGracz;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void  OnTriggerEnter2D(Collider2D collision)
    {
       if(collision.gameObject.name == "Player")
        {
            Debug.Log("śmierc");
            
           
           
        }
}
}
