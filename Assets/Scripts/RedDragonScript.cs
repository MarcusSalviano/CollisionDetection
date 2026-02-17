using UnityEngine;
using System.Collections;

public class RedDragonScript : CollisionObject 
{
    public GameObject redDragon;
    public GameObject redDragonBoundingBox;
    public GameObject redDragonBoundingSphere;
    
    public float playerSpeed = 100;
	private float speed = 100;
    private Rect rectAux;
    private Rect rectAuxBB;
    private int xLimit = 800;
    private int yLimit = 600;
	private Vector2 direction;
    //private float wallLimitX = 30.0f;
    //private float wallLimitY = 30.0f;
    
	// Use this for initialization
	void Start () 
    {
        //selfObject = redDragon;
        //boundingBox = boundingBox;
        //boundingSphere = boundingSphere;
        //type = "asteroid";
        //index = CameraScript.asteroidCount;

        selfObject = redDragon;
        selfBoundingBox = redDragonBoundingBox;
        selfBoundingSphere = redDragonBoundingSphere;
        type = "red dragon";
		CameraScript.redDragonCount++;
        index = CameraScript.shipCount;
		CameraScript.objectCount++;
        objectIndex = CameraScript.objectCount;
		

        CameraScript.objectsList.Add(CameraScript.objectCount, this);
		
		//selfIndex = CameraScript.shipCount;
		
		redDragonBoundingBox = (GameObject)Instantiate(redDragonBoundingBox, redDragon.transform.position, Quaternion.identity);
        redDragonBoundingSphere = (GameObject)Instantiate(redDragonBoundingSphere, redDragon.transform.position, Quaternion.identity);

        redDragonBoundingBox.guiTexture.enabled = false;
        redDragonBoundingSphere.guiTexture.enabled = false;
		
        //Rect rectAuxBB = redDragonBoundingBox.guiTexture.pixelInset;        
        //redDragon = gameObject;
        redDragonBoundingBox.guiTexture.enabled = false;
        redDragonBoundingSphere.guiTexture.enabled = false;
        rectAux = redDragon.guiTexture.pixelInset;
        //rectAux.center = new Vector2(xLimit/2, yLimit/2);
        //rectAuxBB.center = new Vector2(xLimit/2, yLimit/2);
        //rectAux.x = xLimit/2;
        //rectAux.y = yLimit/2;
		
		//rectAux.x = (CameraScript.indexInLine * 70) + CameraScript.lineFix;
		//rectAux.y = 500;
		
		if(CameraScript.allObjects)
		{
			CameraScript.lineLevel = 1;
			CameraScript.lineOrientation = 0;
			CameraScript.lineFix = 120;
			CameraScript.lineSpace = 70;
			CameraScript.objectsInLine = 8;
			if(CameraScript.indexInLine > 7)
			{
				CameraScript.indexInLine = 0;
			}
		}
		
		//CameraScript.indexInLine++;
		if(CameraScript.lineOrientation == 0)
		{			
			int fixY = 60;
			int fixY1 = 330 + (CameraScript.lineLevel*110) - fixY;
			int fixY2 = 600 - fixY1 - fixY;
			
			if(!CameraScript.allObjects)
			{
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
			else
			{
				rectAux.x = (CameraScript.indexInLine * CameraScript.lineSpace) + CameraScript.lineFix;		
				rectAux.y = fixY2;
			}
			
		}
		else if(CameraScript.lineOrientation == 1)
		{
			int fixX1 = 500 + (CameraScript.lineLevel*90);
			int fixX2 = 800 - fixX1;
			int fixY = 20;
			
			if(CameraScript.currentLine % 4 == 3)
			{
				rectAux.x = fixX1;		
				rectAux.y = (CameraScript.indexInLine * CameraScript.lineSpace) + CameraScript.lineFix - fixY;	
			}
			else if(CameraScript.currentLine % 4 == 0)
			{
				rectAux.x = fixX2;		
				rectAux.y = (CameraScript.indexInLine * CameraScript.lineSpace) + CameraScript.lineFix - fixY;	
			}
			
		}	
		
		CameraScript.indexInLine++;
		if(CameraScript.indexInLine == 5)
		{
			CameraScript.currentLine++;
			//CameraScript.trace("currentLine = " + CameraScript.currentLine);
		}
		
        redDragon.guiTexture.pixelInset = rectAux;
        redDragonBoundingBox.guiTexture.pixelInset = rectAux;
        redDragonBoundingSphere.guiTexture.pixelInset = rectAux;
				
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

        //Texture2D asteroidTexture = (Texture2D)redDragon.guiTexture.texture;
        //Color asteroidTextureColor16 = asteroidTexture.GetPixel(22,16);
        //Color asteroidTextureColor48 = asteroidTexture.GetPixel(22,48);

        //Debug.Log("Asteroid(22,16) -> R=" + asteroidTextureColor16.r + " G=" + asteroidTextureColor16.g + " B=" + asteroidTextureColor16.b + " Alpha = " + asteroidTextureColor16.a);
        //Debug.Log("Asteroid(22,48) -> R=" + asteroidTextureColor48.r + " G=" + asteroidTextureColor48.g + " B=" + asteroidTextureColor48.b + " Alpha = " + asteroidTextureColor48.a);
	}
	
	// Update is called once per frame
    void Update()
    {        
		if (CameraScript.visible)
        {
            if (CameraScript.boudingBoxBool)
            {
                redDragonBoundingBox.guiTexture.enabled = true;
                redDragonBoundingSphere.guiTexture.enabled = false;
            }
            else if (CameraScript.boundingSphereBool)
            {
                redDragonBoundingBox.guiTexture.enabled = false;
                redDragonBoundingSphere.guiTexture.enabled = true;
            }
        }
        else
        {
            redDragonBoundingBox.guiTexture.enabled = false;
            redDragonBoundingSphere.guiTexture.enabled = false;
        }		
		
		if(!CameraScript.startMovement)
		{
			return;
		}
		
        float amtToMove;

        rectAux = redDragon.guiTexture.pixelInset;

        float redDragonLeft = redDragon.guiTexture.pixelInset.x;
        float redDragonRight = redDragon.guiTexture.pixelInset.x + redDragon.guiTexture.pixelInset.width;
        float redDragonTop = redDragon.guiTexture.pixelInset.y + redDragon.guiTexture.pixelInset.height;
        float redDragonBottom = redDragon.guiTexture.pixelInset.y;
		
		if (redDragonLeft < 0)
        {
            rectAux.x = 0;
            direction.x = direction.x * -1;
        }
        else if (redDragonRight > xLimit)
        {
            rectAux.x = xLimit - redDragon.guiTexture.pixelInset.width;
            direction.x = direction.x * -1;
        }

        if (redDragonBottom < 0)
        {
            rectAux.y = 0;
            direction.y = direction.y * -1;
        }
        else if (redDragonTop > yLimit)
        {
            rectAux.y = yLimit - redDragon.guiTexture.pixelInset.height;
            direction.y = direction.y * -1;
        }
		
		amtToMove = direction.x * speed * Time.deltaTime;
        rectAux.x += amtToMove;
        amtToMove = direction.y * speed * Time.deltaTime;
        rectAux.y += amtToMove;        
                                
        redDragon.guiTexture.pixelInset = rectAux;
        redDragonBoundingBox.guiTexture.pixelInset = rectAux;
        redDragonBoundingSphere.guiTexture.pixelInset = rectAux;

        //amtToMove = Input.GetAxisRaw("Horizontal") * playerSpeed * Time.deltaTime;
        //rectAux.x += amtToMove;
        
        //if(redDragonLeft < 0)
        //{
        //    rectAux.x = 0;
        //}
        //else if (redDragonRight > xLimit)
        //{
        //    rectAux.x = xLimit - redDragon.guiTexture.pixelInset.width;
        //}

        //amtToMove = Input.GetAxisRaw("Vertical") * playerSpeed * Time.deltaTime;
        //rectAux.y += amtToMove;

        //if(redDragonBottom < 0)
        //{
        //    rectAux.y = 0;
        //}
        //else if (redDragonTop > yLimit)
        //{
        //    rectAux.y = yLimit - redDragon.guiTexture.pixelInset.height;
        //}

        //rectAuxBB = redDragonBoundingBox.guiTexture.pixelInset;
        //rectAuxBB.center = rectAux.center;
        //redDragon.guiTexture.pixelInset = rectAux;
        //redDragonBoundingBox.guiTexture.pixelInset = rectAuxBB;
        //redDragonBoundingSphere.guiTexture.pixelInset = rectAux;

        //Texture2D texture = (Texture2D)redDragon.texture;
        //Color colorTexture = texture.GetPixel(Mathf.FloorToInt(redDragon.pixelInset.center.x - redDragon.pixelInset.x), Mathf.FloorToInt(redDragon.pixelInset.center.y - redDragon.pixelInset.y));
        //Debug.Log("getPixel(" + Mathf.FloorToInt(redDragon.pixelInset.center.x - redDragon.pixelInset.x) + "," + Mathf.FloorToInt(redDragon.pixelInset.center.y - redDragon.pixelInset.y) + ")");
        //Debug.Log("Center(" + Mathf.FloorToInt(redDragon.pixelInset.center.x) + "," + Mathf.FloorToInt(redDragon.pixelInset.center.y) + ")");
        //Debug.Log("Color -> R=" + colorTexture.r + " G=" + colorTexture.g + " B=" + colorTexture.b + "Alpha -> " + colorTexture.a);
        
        selfObject = redDragon;
        selfBoundingBox = redDragonBoundingBox;
        selfBoundingSphere = redDragonBoundingSphere;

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
