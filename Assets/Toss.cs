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
    public float MaxtossForce =20;
    public float predkoscPowrotu = 50;
    public float rotateSpeed = 200f;
    private bool wyposarzony;
    private bool uziemionyAxe = false;
    public float jumppadforce = 7;
    [SerializeField]  private float tossForce =5;
    public float deltaForce = 5;



    public Rigidbody2D rbAxe;
    public GameObject goAxe;

    public Rigidbody2D rbGracz;

    public Collider2D coGracz;
     public Collider2D coAxe;

   

   



    void Start()
    {
        wyposarzony = true;
      rbAxe.bodyType = RigidbodyType2D.Kinematic;
      tossForce = 5;

    }
    
    void Update()
    {
        Rzut();
        Powrot();
        AxeUziemiony();
        Przyzwanie();
    }

    void AxeUziemiony()
    {
        if(rbAxe.constraints == RigidbodyConstraints2D.FreezeAll)
        {
            uziemionyAxe = true;
            Physics2D.IgnoreCollision(coAxe,coGracz,false);
            if(goAxe.transform.localScale.x <1)
            {
            goAxe.transform.localScale += new Vector3(1f, 0f, 0f);
            }
        }
        else
        {
            uziemionyAxe = false;
        }


    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("axe") && uziemionyAxe)
        {
           
             rbGracz.AddForce(Vector3.up * jumppadforce , ForceMode2D.Impulse);
            
        }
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

        if(Input.GetKey(KeyCode.Mouse0) && tossForce < MaxtossForce)
            {
                tossForce += Time.deltaTime *deltaForce;

            }

        if(Input.GetKeyUp(KeyCode.Mouse0))
        {
            Physics2D.IgnoreCollision(coAxe,coGracz,true);
            Debug.Log("rzut");
            rbAxe.bodyType = RigidbodyType2D.Dynamic;
            wyposarzony = false;

            rbAxe.AddForce(kierunekRzutu *tossForce,ForceMode2D.Impulse);
            tossForce =5;
            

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
                rbAxe.constraints = RigidbodyConstraints2D.None;
                goAxe.GetComponent<BoxCollider2D>().enabled = false;
                Vector2  kierunek = ((Vector2)hand.transform.position - rbAxe.position).normalized;
                float iloscRotacji = Vector3.Cross(kierunek,transform.up).z;
                rbAxe.angularVelocity = -iloscRotacji *rotateSpeed;

                Vector3 obrot =new Vector3(0f,0f,45f);
                goAxe.transform.Rotate(obrot  * 15 * Time.deltaTime );


             rbAxe.velocity =  kierunek *  predkoscPowrotu;
              if(goAxe.transform.localScale.x >1)
                {
                     goAxe.transform.localScale -= new Vector3(1f, 0f, 0f);
                }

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
    void Przyzwanie()
    {
        if(!wyposarzony && uziemionyAxe)
        {
            
            if(Input.GetKey(KeyCode.Mouse0))
            {
               
                 Vector2  kierunek = ((Vector2)rbAxe.transform.position - rbGracz.position).normalized;
                float iloscRotacji = Vector3.Cross(kierunek,transform.up).z;
                rbGracz.angularVelocity = -iloscRotacji *rotateSpeed;

                rbGracz.velocity =  kierunek *  predkoscPowrotu;




               

                

            }
            
            
            
        }
    }


}
