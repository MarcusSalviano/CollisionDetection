using UnityEngine;
using System.Collections;
using System;

public class Asteroid2Script : CollisionObject 
{
    public GameObject asteroid;
    public GameObject asteroidBoundingBox;
    public GameObject asteroidBoundingSphere;	
          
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
    private int otherAsteroidIndex;
    //private CollisionObject collisionObject;

	// Use this for initialization
	void Start () 
    {        
		Scene2Script.trace("Entrou no start do asteroid");
        selfObject = asteroid;
        selfBoundingBox = asteroidBoundingBox;
        selfBoundingSphere = asteroidBoundingSphere;
        type = "asteroid";
        Scene2Script.asteroidCount++;
		index = Scene2Script.asteroidCount;
        Scene2Script.objectCount++;
		objectIndex = Scene2Script.objectCount;
		Scene2Script.objectsList.Add(Scene2Script.objectCount, this);
        
        asteroidBoundingBox = (GameObject)Instantiate(asteroidBoundingBox, asteroid.transform.position, Quaternion.identity);
        asteroidBoundingSphere = (GameObject)Instantiate(asteroidBoundingSphere, asteroid.transform.position, Quaternion.identity);

        asteroidBoundingBox.guiTexture.enabled = false;
        asteroidBoundingSphere.guiTexture.enabled = false;
        
        rectAux = asteroid.guiTexture.pixelInset;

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

		
        asteroid.guiTexture.pixelInset = rectAux;
        asteroidBoundingBox.guiTexture.pixelInset = rectAux;
        asteroidBoundingSphere.guiTexture.pixelInset = rectAux;
		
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
                asteroidBoundingBox.guiTexture.enabled = true;
                asteroidBoundingSphere.guiTexture.enabled = false;
            }
            else if (Scene2Script.boundingSphereBool)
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
		
		if(!Scene2Script.startMovement)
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
							//Scene2Script.collisionCount++;
							Scene2Script.startMovement = false;
						}
                    }

                    if (Scene2Script.boundingSphereBool)
                    {
                        if(CollisionMethods2.collisionDetectionSphere(ref selfCollisionObject, ref otherCollisionObject))
						{
							direction.x = direction.x * -1;
							direction.y = direction.y * -1;
							//Scene2Script.collisionCount++;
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
