using UnityEngine;
using System.Collections;
using System;

public class AsteroidScript : CollisionObject 
{
    public GameObject asteroid;
    public GameObject asteroidBoundingBox;
    public GameObject asteroidBoundingSphere;	
          
    private Rect rectAux;    
    private float speed = 100;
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
    private int otherAsteroidIndex;
    //private CollisionObject collisionObject;

	// Use this for initialization
	void Start () 
    {
        //collisionObject = new CollisionObject();
        //collisionObject.selfObject = asteroid;
        //collisionObject.boundingBox = asteroidBoundingBox;
        //collisionObject.boundingSphere = asteroidBoundingSphere;
        //collisionObject.type = "asteroid";
        //collisionObject.index = CameraScript.asteroidCount;
		
        selfObject = asteroid;
        selfBoundingBox = asteroidBoundingBox;
        selfBoundingSphere = asteroidBoundingSphere;
        type = "asteroid";
        CameraScript.asteroidCount++;
		index = CameraScript.asteroidCount;
        CameraScript.objectCount++;
		objectIndex = CameraScript.objectCount;		
		//CameraScript.trace("AsteroidScript objectCount=" + CameraScript.objectCount);
		CameraScript.objectsList.Add(CameraScript.objectCount, this);

        //collision = false;
        //collisionShip = false;
        //collisionPP = false;
        //collisionShipPP = false;

        //selfIndex = CameraScript.asteroidCount;
		
        
        asteroidBoundingBox = (GameObject)Instantiate(asteroidBoundingBox, asteroid.transform.position, Quaternion.identity);
        asteroidBoundingSphere = (GameObject)Instantiate(asteroidBoundingSphere, asteroid.transform.position, Quaternion.identity);

        asteroidBoundingBox.guiTexture.enabled = false;
        asteroidBoundingSphere.guiTexture.enabled = false;
        
        rectAux = asteroid.guiTexture.pixelInset;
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
				rectAux.x = fixX1;		
				rectAux.y = (CameraScript.indexInLine * CameraScript.lineSpace) + CameraScript.lineFix;
			}
			
		}	
		
		CameraScript.indexInLine++;
		if(CameraScript.indexInLine == 5)
		{
			CameraScript.currentLine++;
			//CameraScript.trace("currentLine = " + CameraScript.currentLine);
		}
		
        asteroid.guiTexture.pixelInset = rectAux;
        asteroidBoundingBox.guiTexture.pixelInset = rectAux;
        asteroidBoundingSphere.guiTexture.pixelInset = rectAux;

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
                asteroidBoundingBox.guiTexture.enabled = true;
                asteroidBoundingSphere.guiTexture.enabled = false;
            }
            else if (CameraScript.boundingSphereBool)
            {
                asteroidBoundingBox.guiTexture.enabled = false;
                asteroidBoundingSphere.guiTexture.enabled = true;
            }
        }
        else
        {
            asteroidBoundingBox.guiTexture.enabled = false;
            asteroidBoundingSphere.guiTexture.enabled = false;            
        }
		
		if(!CameraScript.startMovement)
		{
			return;
		}
		
        float amtToMove;
        
        float asteroidLeft = asteroidBoundingBox.guiTexture.pixelInset.x;
        float asteroidRight = asteroidBoundingBox.guiTexture.pixelInset.x + asteroid.guiTexture.pixelInset.width;
        float asteroidTop = asteroidBoundingBox.guiTexture.pixelInset.y + asteroid.guiTexture.pixelInset.height;
        float asteroidBottom = asteroidBoundingBox.guiTexture.pixelInset.y;

        if (asteroidLeft < 0)
        {
            rectAux.x = 0;
            direction.x = direction.x * -1;
        }
        else if (asteroidRight > xLimit)
        {
            rectAux.x = xLimit - asteroid.guiTexture.pixelInset.width;
            direction.x = direction.x * -1;
        }

        if (asteroidBottom < 0)
        {
            rectAux.y = 0;
            direction.y = direction.y * -1;
        }
        else if (asteroidTop > yLimit)
        {
            rectAux.y = yLimit - asteroid.guiTexture.pixelInset.height;
            direction.y = direction.y * -1;
        }
		
		amtToMove = direction.x * speed * Time.deltaTime;
        rectAux.x += amtToMove;
        amtToMove = direction.y * speed * Time.deltaTime;
        rectAux.y += amtToMove;        
                                
        asteroid.guiTexture.pixelInset = rectAux;
        asteroidBoundingBox.guiTexture.pixelInset = rectAux;
        asteroidBoundingSphere.guiTexture.pixelInset = rectAux;

		//collisionObject.selfObject = asteroid;
        //collisionObject.boundingBox = asteroidBoundingBox;
        //collisionObject.boundingSphere = asteroidBoundingSphere;
		
		selfObject = asteroid;
        selfBoundingBox = asteroidBoundingBox;
        selfBoundingSphere = asteroidBoundingSphere;
		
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
