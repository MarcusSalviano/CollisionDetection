using UnityEngine;
using System.Collections;

public class YellowTriangleScript : CollisionObject {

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
        //collisionObject.index = CameraScript.yellowTriangleCount;
		
        selfObject = yellowTriangle;
        selfBoundingBox = yellowTriangleBoundingBox;
        selfBoundingSphere = yellowTriangleBoundingSphere;
        type = "yellow triangle";
        CameraScript.yellowTriangleCount++;
		index = CameraScript.yellowTriangleCount;
        CameraScript.objectCount++;
		objectIndex = CameraScript.objectCount;		
		//CameraScript.trace("yellowTriangleScript objectCount=" + CameraScript.objectCount);
		CameraScript.objectsList.Add(CameraScript.objectCount, this);

        //collision = false;
        //collisionShip = false;
        //collisionPP = false;
        //collisionShipPP = false;

        //selfIndex = CameraScript.yellowTriangleCount;
		
        
        yellowTriangleBoundingBox = (GameObject)Instantiate(yellowTriangleBoundingBox, yellowTriangle.transform.position, Quaternion.identity);
        yellowTriangleBoundingSphere = (GameObject)Instantiate(yellowTriangleBoundingSphere, yellowTriangle.transform.position, Quaternion.identity);

        yellowTriangleBoundingBox.guiTexture.enabled = false;
        yellowTriangleBoundingSphere.guiTexture.enabled = false;
        
        rectAux = yellowTriangle.guiTexture.pixelInset;
        //rectAux.x = UnityEngine.Random.Range(0, xLimit-50);
        //rectAux.y = UnityEngine.Random.Range(0, yLimit-50);
		
		if(CameraScript.allObjects)
		{
			CameraScript.lineLevel = 3;
			CameraScript.lineOrientation = 1;
			CameraScript.lineFix = 100;
			CameraScript.lineSpace = 40;
			CameraScript.objectsInLine = 10;
			if(CameraScript.indexInLine > 9)
			{
				CameraScript.indexInLine = 0;
			}
		}
				
		if(CameraScript.lineOrientation == 0)
		{			
			int fixY1 = 300 + (CameraScript.lineLevel*80);
			int fixY2 = 600 - fixY1;
			
			if(CameraScript.currentLine % 4 == 1)
			{
				rectAux.x = (CameraScript.indexInLine * CameraScript.lineSpace) + CameraScript.lineFix;		
				rectAux.y = fixY1;				
			}
			else if(CameraScript.currentLine % 4 == 2)
			{
				rectAux.x = (CameraScript.indexInLine * CameraScript.lineSpace) + CameraScript.lineFix;		
				rectAux.y = fixY2;
			}
			
		}
		else if(CameraScript.lineOrientation == 1)
		{
			int fixX1 = 480 + (CameraScript.lineLevel*70);
			int fixX2 = 800 - fixX1;
			
			if(!CameraScript.allObjects)
			{
				if(CameraScript.currentLine % 4 == 3)
				{
					rectAux.x = fixX1;		
					rectAux.y = (CameraScript.indexInLine * CameraScript.lineSpace) + CameraScript.lineFix;	
				}
				else if(CameraScript.currentLine % 4 == 0)
				{
					rectAux.x = fixX2;		
					rectAux.y = (CameraScript.indexInLine * CameraScript.lineSpace) + CameraScript.lineFix;	
				}
			}
			else
			{
				rectAux.x = fixX2 - 40;		
				rectAux.y = (CameraScript.indexInLine * CameraScript.lineSpace) + CameraScript.lineFix;
			}
			
		}	
		
		CameraScript.indexInLine++;
		if(CameraScript.indexInLine == 5)
		{
			CameraScript.currentLine++;
			//CameraScript.trace("currentLine = " + CameraScript.currentLine);
		}
		
        yellowTriangle.guiTexture.pixelInset = rectAux;
        yellowTriangleBoundingBox.guiTexture.pixelInset = rectAux;
        yellowTriangleBoundingSphere.guiTexture.pixelInset = rectAux;

        //do
        //{
        //    x = (float)UnityEngine.Random.Range(-1, 1);
        //    if (x == 0)
        //    {
        //        y = (float)UnityEngine.Random.Range(-1, 1);
        //    }
        //    else
        //    {
        //        y = 0;
        //    }
        //} while (x == 0 && y == 0);

        //direction = new Vector2(x,y);
		
		switch(CameraScript.objectCount % 4)
		{
			case 0:
				direction = new Vector2(0,1);
			break;
			
			case 1:
				direction = new Vector2(1,0);
			break;
			
			case 2:
				direction = new Vector2(0,-1);
			break;
			
			case 3:
				direction = new Vector2(-1,0);
			break;
		}
	}
	
	// Update is called once per frame
	void Update () 
    {
		if (CameraScript.visible)
        {
            if (CameraScript.boudingBoxBool)
            {
                yellowTriangleBoundingBox.guiTexture.enabled = true;
                yellowTriangleBoundingSphere.guiTexture.enabled = false;
            }
            else if (CameraScript.boundingSphereBool)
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
		
		if(!CameraScript.startMovement)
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
		
		//CameraScript.trace ("CameraScript.objectsList.Count = " + CameraScript.objectsList.Count);
		
        for (int otherObjectIndex = 1; otherObjectIndex <= CameraScript.objectsList.Count; otherObjectIndex++)
        {
			
            if (objectIndex != otherObjectIndex)
            {
                CollisionObject selfCollisionObject = CameraScript.objectsList[objectIndex];
                CollisionObject otherCollisionObject = CameraScript.objectsList[otherObjectIndex];
                //if (!selfCollisionObject.inCollision)
                {
                    if (CameraScript.boudingBoxBool)
                    {
                        if(CollisionMethods.collisionDetectionAABB(ref selfCollisionObject, ref otherCollisionObject))
						{							
							direction.x = direction.x * -1;
							direction.y = direction.y * -1;
							CameraScript.collisionCount++;
						}
                    }

                    if (CameraScript.boundingSphereBool)
                    {
                        if(CollisionMethods.collisionDetectionSphere(ref selfCollisionObject, ref otherCollisionObject))
						{
							direction.x = direction.x * -1;
							direction.y = direction.y * -1;
							CameraScript.collisionCount++;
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
