using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class Toss : MonoBehaviour
{
    public GameObject hand;
    public Transform gracz;


    public float odleglosc =5;
    public float tossForce =10;
    public float predkoscPowrotu = 50;
    public float rotateSpeed = 200f;
    private bool wyposarzony;



    public Rigidbody2D rbAxe;
    public GameObject goAxe;

   



    void Start()
    {
        wyposarzony = true;
      rbAxe.bodyType = RigidbodyType2D.Kinematic;

    }
    
    void Update()
    {
        Rzut();
        Powrot();
    }
    void Rzut()
    {
        if(wyposarzony)
        {
        Vector3 pozycjaMyszy = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        pozycjaMyszy.z = 0;

        Vector3 kierunekRzutu = (pozycjaMyszy - gracz.position).normalized;

        hand.transform.position = gracz.position + (Vector3)(kierunekRzutu * odleglosc );

        float kat = Mathf.Atan2(kierunekRzutu.y, kierunekRzutu.x) * Mathf.Rad2Deg;

        hand.transform.rotation = Quaternion.Euler(0,0,kat);

        if(Input.GetKeyDown(KeyCode.Mouse0))
        {
            Debug.Log("rzut");
            rbAxe.bodyType = RigidbodyType2D.Dynamic;
            wyposarzony = false;

            rbAxe.AddForce(kierunekRzutu *tossForce,ForceMode2D.Impulse);

            goAxe.GetComponent<BoxCollider2D>().enabled = true;

        
           
        }

        }
    }
    void Powrot()
    {
        if(!wyposarzony)
        {
            if(Input.GetKey(KeyCode.Mouse1))
            {
                goAxe.GetComponent<BoxCollider2D>().enabled = false;
                Vector2  kierunek = ((Vector2)hand.transform.position - rbAxe.position).normalized;
                float iloscRotacji = Vector3.Cross(kierunek,transform.up).z;
                rbAxe.angularVelocity = -iloscRotacji *rotateSpeed;

                Vector3 obrot =new Vector3(0f,0f,45f);
                goAxe.transform.Rotate(obrot  * 15 * Time.deltaTime );


             rbAxe.velocity =  kierunek *  predkoscPowrotu;

            if(Vector2.Distance(goAxe.transform.position,hand.transform.position) <= 0.5f)
            {
                rbAxe.velocity = Vector2.zero;
                rbAxe.angularVelocity = 0f;

                rbAxe.position = hand.transform.position;
                wyposarzony = true;
                rbAxe.bodyType = RigidbodyType2D.Kinematic;

            }

            }
            
        }
    }


}
