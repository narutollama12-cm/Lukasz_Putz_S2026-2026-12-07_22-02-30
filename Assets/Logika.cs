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
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    

    public void RestartGry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Koniec()
    {
        koniecgry.SetActive(true);
    }


}
