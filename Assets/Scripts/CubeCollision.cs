using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubeCollision : MonoBehaviour
{

    CubeScript cubeData;

 void OnCollisionEnter(Collision col)
 {
    Debug.Log("Hubo Collisión!!!!");
    cubeData = col.gameObject.GetComponent<CubeScript>();
    Debug.Log("Nombre del otro objeto:" + cubeData.objectName);
 }
}
