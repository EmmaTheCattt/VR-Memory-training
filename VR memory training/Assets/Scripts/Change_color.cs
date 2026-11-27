using System;
using UnityEngine;

public class Change_color : MonoBehaviour
{

    public Material PaintColor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent<MeshRenderer>(out MeshRenderer Render))
        {
            if (other.gameObject.CompareTag("Paintable"))
            {
                other.gameObject.GetComponent<MeshRenderer>().material = PaintColor;
                Debug.Log("FOUND!!");
            }
        }
        else
        {
            Debug.Log("Does not have meshrenderer...");
        }
    }
}
