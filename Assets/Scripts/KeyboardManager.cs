using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyboardManager : MonoBehaviour
{
    public List<Key> keys = new List<Key>();

    void Start()
    {
        Key[] foundKeys = GameObject.FindObjectsOfType<Key>();
        keys.AddRange(foundKeys);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            BorrarTeclaAlAzar();
        }
    }

    void BorrarTeclaAlAzar()
    {
        if (keys.Count > 0)
        {
            int indiceAzar = Random.Range(0, keys.Count);

            Key teclaABorrar = keys[indiceAzar];

            if (teclaABorrar != null)
            {
                Debug.Log("Espacio presionado: Borrando la tecla " + teclaABorrar.gameObject.name);

                Destroy(teclaABorrar.gameObject);
            }
            keys.RemoveAt(indiceAzar);
        }
        else
        {
            Debug.Log("¡Ya no quedan más teclas para borrar!");
        }
    }
}