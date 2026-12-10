using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AxeLogicScript : MonoBehaviour
{
    


    public Toss skryptRzutu;
    public Rigidbody2D rb;
     
    // Start is called before the first frame update
    void Start()
    {
        skryptRzutu = GameObject.FindGameObjectWithTag("Player").GetComponent<Toss>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

     void OnCollisionEnter2D(Collision2D collision)
    {
        {
        
        
        if(collision.gameObject.tag == "Platform")
        {
            Debug.Log("oho");
    
          rb.velocity = Vector2.zero;
          rb.angularVelocity = 0f;
          rb.transform.rotation = Quaternion.identity; 
         
          
          rb.constraints = RigidbodyConstraints2D.FreezeAll;
           

          

        }
        }

        

    }

     

        
}
