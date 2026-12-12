using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.UIElements;

public class graczek : MonoBehaviour
{
     public float speed = 5;
     public float jumpForce = 10;
     public Rigidbody2D rb;
     
     public LayerMask groundLayer;
     public LayerMask axeLayer;
     public Transform groundCheckPos;
     public Vector2 groundCheckSize = new Vector2(0.5f , 0.05f);
     public float slowmowlocie = 2f;
     public float normalspeed = 5;

     private float coyotTime = 0.2f;
     private float coyotelicznik;
     
     public Logika skryptLogiki;

     
     

  
     public GameObject siekiera;
     

    void Start()
    {
        skryptLogiki = GameObject.FindGameObjectWithTag("logic").GetComponent<Logika>();
         
    }

    void Update()
    {
        
        Move();
        jump();
       
        
       
       
       
      
       


    }
  

    void Move()
    {
    
    
     float horizontal = Input.GetAxis("Horizontal");
     if(skryptLogiki.koniecgry.activeSelf == false)
        {
           

            if(Uziemiony())
        {
                rb.velocity = new Vector2(horizontal * speed,rb.velocity.y);
        }
        else
        {
            rb.velocity = new Vector2(horizontal * speed / slowmowlocie,rb.velocity.y);
        }
            
        }
        
    }
    void jump()
    {
        if(skryptLogiki.koniecgry.activeSelf == false)
        {
       if(Uziemiony())
        {
            coyotelicznik = coyotTime;
        }
        else
        {
            coyotelicznik -= Time.deltaTime;
        }
        if(coyotelicznik > 0f)
        {
             if( Input.GetKeyDown(KeyCode.Space) && rb.velocity.y <= 0f)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode2D.Impulse);
           
        }

        if(Input.GetKeyDown(KeyCode.Space) && rb.velocity.y >0f)
            {
                rb.AddForce(Vector3.up * jumpForce * 0.5f, ForceMode2D.Impulse);

                coyotelicznik = 0f;
            }

       
        
        }
        if(Input.GetKeyUp(KeyCode.Space) && rb.velocity.y >0f)
            {
                rb.velocity = new Vector2(0,rb.velocity.y);
            }





        }

    }
    private void OnDrawGizmoSelected()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(groundCheckPos.position,groundCheckSize);
    }
    private bool Uziemiony()
    {
        if(Physics2D.OverlapBox(groundCheckPos.position, groundCheckSize,0, groundLayer) )
        {
            return true;
        }
        return false;

    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.name == "korona")
        {
            Debug.Log("KoniecGry");
           skryptLogiki.Koniec();
           
        }
       
    }
   

 

  
    
}

