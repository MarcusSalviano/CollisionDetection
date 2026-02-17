using UnityEngine;
using System.Collections;

public class YellowTriangle2Script : CollisionObject {

	public GameObject yellowTriangle;
    public GameObject yellowTriangleBoundingBox;
    public GameObject yellowTriangleBoundingSphere;	
          
    private Rect rectAux;    
    private float speed = 100
		;
    //private int selfIndex;
    private float x;
    private float y;
    private Vector2 direction;
    //private bool collision;
	//private bool collisionShip;
    //private bool collisionPP;
    //private bool collisionShipPP;    
    
    private int xLimit = 800;
    private int yLimit = 600;
    private int otheryellowTriangleIndex;
    //private CollisionObject collisionObject;

	// Use this for initialization
	void Start () 
    {
        //collisionObject = new CollisionObject();
        //collisionObject.selfObject = yellowTriangle;
        //collisionObject.boundingBox = yellowTriangleBoundingBox;
        //collisionObject.boundingSphere = yellowTriangleBoundingSphere;
        //collisionObject.type = "yellowTriangle";
        //collisionObject.index = Scene2Script.yellowTriangleCount;
		
        selfObject = yellowTriangle;
        selfBoundingBox = yellowTriangleBoundingBox;
        selfBoundingSphere = yellowTriangleBoundingSphere;
        type = "yellow triangle";
        Scene2Script.yellowTriangleCount++;
		index = Scene2Script.yellowTriangleCount;
        Scene2Script.objectCount++;
		objectIndex = Scene2Script.objectCount;		
		//Scene2Script.trace("yellowTriangleScript objectCount=" + Scene2Script.objectCount);
		Scene2Script.objectsList.Add(Scene2Script.objectCount, this);

        //collision = false;
        //collisionShip = false;
        //collisionPP = false;
        //collisionShipPP = false;

        //selfIndex = Scene2Script.yellowTriangleCount;
		
        
        yellowTriangleBoundingBox = (GameObject)Instantiate(yellowTriangleBoundingBox, yellowTriangle.transform.position, Quaternion.identity);
        yellowTriangleBoundingSphere = (GameObject)Instantiate(yellowTriangleBoundingSphere, yellowTriangle.transform.position, Quaternion.identity);

        yellowTriangleBoundingBox.guiTexture.enabled = false;
        yellowTriangleBoundingSphere.guiTexture.enabled = false;
        
        rectAux = yellowTriangle.guiTexture.pixelInset;
        
		if(Scene2Script.objectCount == 1)
		{
			rectAux.x = 250;
			rectAux.y = 300;
		}
		else if(Scene2Script.objectCount == 2)
		{
			rectAux.x = 500;
			rectAux.y = 280;
		}
		
        yellowTriangle.guiTexture.pixelInset = rectAux;
        yellowTriangleBoundingBox.guiTexture.pixelInset = rectAux;
        yellowTriangleBoundingSphere.guiTexture.pixelInset = rectAux;

		if(Scene2Script.objectCount == 1)
		{
			direction = new Vector2(1,0);
		}
		else if(Scene2Script.objectCount == 2)
		{
			direction = new Vector2(-1,0);
		}
	}
	
	// Update is called once per frame
	void Update () 
    {
		if (Scene2Script.visible)
        {
            if (Scene2Script.boudingBoxBool)
            {
                yellowTriangleBoundingBox.guiTexture.enabled = true;
                yellowTriangleBoundingSphere.guiTexture.enabled = false;
            }
            else if (Scene2Script.boundingSphereBool)
            {
                yellowTriangleBoundingBox.guiTexture.enabled = false;
                yellowTriangleBoundingSphere.guiTexture.enabled = true;
            }
        }
        else
        {
            yellowTriangleBoundingBox.guiTexture.enabled = false;
            yellowTriangleBoundingSphere.guiTexture.enabled = false;            
        }
		
		if(!Scene2Script.startMovement)
		{
			return;
		}
		
        float amtToMove;
        
        float yellowTriangleLeft = yellowTriangleBoundingBox.guiTexture.pixelInset.x;
        float yellowTriangleRight = yellowTriangleBoundingBox.guiTexture.pixelInset.x + yellowTriangle.guiTexture.pixelInset.width;
        float yellowTriangleTop = yellowTriangleBoundingBox.guiTexture.pixelInset.y + yellowTriangle.guiTexture.pixelInset.height;
        float yellowTriangleBottom = yellowTriangleBoundingBox.guiTexture.pixelInset.y;

        if (yellowTriangleLeft < 0)
        {
            rectAux.x = 0;
            direction.x = direction.x * -1;
        }
        else if (yellowTriangleRight > xLimit)
        {
            rectAux.x = xLimit - yellowTriangle.guiTexture.pixelInset.width;
            direction.x = direction.x * -1;
        }

        if (yellowTriangleBottom < 0)
        {
            rectAux.y = 0;
            direction.y = direction.y * -1;
        }
        else if (yellowTriangleTop > yLimit)
        {
            rectAux.y = yLimit - yellowTriangle.guiTexture.pixelInset.height;
            direction.y = direction.y * -1;
        }
		
		amtToMove = direction.x * speed * Time.deltaTime;
        rectAux.x += amtToMove;
        amtToMove = direction.y * speed * Time.deltaTime;
        rectAux.y += amtToMove;        
                                
        yellowTriangle.guiTexture.pixelInset = rectAux;
        yellowTriangleBoundingBox.guiTexture.pixelInset = rectAux;
        yellowTriangleBoundingSphere.guiTexture.pixelInset = rectAux;

		//collisionObject.selfObject = yellowTriangle;
        //collisionObject.boundingBox = yellowTriangleBoundingBox;
        //collisionObject.boundingSphere = yellowTriangleBoundingSphere;
		
		selfObject = yellowTriangle;
        selfBoundingBox = yellowTriangleBoundingBox;
        selfBoundingSphere = yellowTriangleBoundingSphere;
		
		//Scene2Script.trace ("Scene2Script.objectsList.Count = " + Scene2Script.objectsList.Count);
		
        for (int otherObjectIndex = 1; otherObjectIndex <= Scene2Script.objectsList.Count; otherObjectIndex++)
        {
			
            if (objectIndex != otherObjectIndex)
            {
                CollisionObject selfCollisionObject = Scene2Script.objectsList[objectIndex];
                CollisionObject otherCollisionObject = Scene2Script.objectsList[otherObjectIndex];
                //if (!selfCollisionObject.inCollision)
                {
                    if (Scene2Script.boudingBoxBool)
                    {
                        if(CollisionMethods2.collisionDetectionAABB(ref selfCollisionObject, ref otherCollisionObject))
						{							
							direction.x = direction.x * -1;
							direction.y = direction.y * -1;
							Scene2Script.startMovement = false;
						}
                    }

                    if (Scene2Script.boundingSphereBool)
                    {
                        if(CollisionMethods2.collisionDetectionSphere(ref selfCollisionObject, ref otherCollisionObject))
						{
							direction.x = direction.x * -1;
							direction.y = direction.y * -1;
							Scene2Script.startMovement = false;
						}
                    }
                }

                if (selfCollisionObject.inCollision)
                {
                    //Debug.Log("[" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss:fff") + "] break");
                    break;
                }
            }
        }
    }  
}
