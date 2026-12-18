using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using Unity.VisualScripting;

public class Logika : MonoBehaviour
{
     public GameObject koniecgry;
     public GameObject meta;
     public GameObject player;
     public Rigidbody2D rbGracz;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            
        }
    }

    

    public void RestartGry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        player.GetComponent<graczek>().enabled  = true;
         player.GetComponent<Toss>().enabled  = true;
         rbGracz.constraints = RigidbodyConstraints2D.None;

    }

    public void Koniec()
    {
        koniecgry.SetActive(true);
        player.GetComponent<graczek>().enabled  = false;
        player.GetComponent<Toss>().enabled  = false;
        rbGracz.constraints = RigidbodyConstraints2D.FreezeAll;

    }


}
