using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class deathloguc : MonoBehaviour
{
    public Rigidbody2D rbGracz;
    public Transform   respawnPoint;
     public GameObject player;
     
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
            StartCoroutine(Respawn());


            
            
           
           
        }
}

    private IEnumerator Respawn()
    {
       player.GetComponent<graczek>().enabled  = false;
        player.GetComponent<Toss>().enabled  = false;

        
        rbGracz.velocity = Vector2.zero;

       

        
        yield return new WaitForSeconds(0.6f);

        
        rbGracz.position = respawnPoint.position;

        rbGracz.velocity = Vector2.zero;

         player.GetComponent<graczek>().enabled  = true;
         player.GetComponent<Toss>().enabled  = true;

       
    }








}
