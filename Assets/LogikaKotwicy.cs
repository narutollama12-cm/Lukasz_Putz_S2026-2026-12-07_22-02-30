using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LogikaKotwicy : MonoBehaviour
{
    public Collider2D coGracz;
     public Collider2D coKotwica;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
         Physics2D.IgnoreCollision(coKotwica,coGracz,true);
    }
}
