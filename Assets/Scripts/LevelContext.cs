using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelContext : MonoBehaviour
{
    [SerializeField] public static List<GameObject> fighters = new List<GameObject>();

    void Awake()
    {
        fighters.Clear();
        foreach(GameObject f in GameObject.FindGameObjectsWithTag("FighterCollider"))
        {
            fighters.Add(f);
            Debug.Log(fighters.Count);
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
