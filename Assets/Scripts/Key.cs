using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour
{
    bool pressed = false;

    void OnMouseDown(){
        pressed = true;
        Debug.Log("Click en "+gameObject.name);
        transform.Translate(0, -1, 0);
        pressed = false;
    }

    void OnMouseUp(){
    if (pressed == false){
    transform.Translate(0, 1, 0);
    }
    }
}