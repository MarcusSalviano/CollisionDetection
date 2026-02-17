using UnityEngine;
using System.Collections;

public class CollisionObject : MonoBehaviour
{
    public string type;
    public int index;
    public int objectIndex;
    public GameObject selfObject;
    public GameObject selfBoundingBox;
    public GameObject selfBoundingSphere;
    public bool inCollision =  false;
}
