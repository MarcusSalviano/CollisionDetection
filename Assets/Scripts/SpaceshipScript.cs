using UnityEngine;
using System.Collections;

public class SpaceshipScript : CollisionObject 
{
    public GameObject spaceShip;
    public GameObject spaceShipBoundingBox;
    public GameObject spaceShipBoundingSphere;
    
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
        //selfObject = spaceShip;
        //boundingBox = boundingBox;
        //boundingSphere = boundingSphere;
        //type = "asteroid";
        //index = CameraScript.asteroidCount;

        selfObject = spaceShip;
        selfBoundingBox = spaceShipBoundingBox;
        selfBoundingSphere = spaceShipBoundingSphere;
        type = "ship";
		CameraScript.shipCount++;
        index = CameraScript.shipCount;
		CameraScript.objectCount++;
        objectIndex = CameraScript.objectCount;
		

        CameraScript.objectsList.Add(CameraScript.objectCount, this);
		
		//selfIndex = CameraScript.shipCount;
		
		spaceShipBoundingBox = (GameObject)Instantiate(spaceShipBoundingBox, spaceShip.transform.position, Quaternion.identity);
        spaceShipBoundingSphere = (GameObject)Instantiate(spaceShipBoundingSphere, spaceShip.transform.position, Quaternion.identity);

        spaceShipBoundingBox.guiTexture.enabled = false;
        spaceShipBoundingSphere.guiTexture.enabled = false;
		
        //Rect rectAuxBB = spaceShipBoundingBox.guiTexture.pixelInset;        
        //spaceShip = gameObject;
        spaceShipBoundingBox.guiTexture.enabled = false;
        spaceShipBoundingSphere.guiTexture.enabled = false;
        rectAux = spaceShip.guiTexture.pixelInset;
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
				rectAux.y = fixY1;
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
		
        spaceShip.guiTexture.pixelInset = rectAux;
        spaceShipBoundingBox.guiTexture.pixelInset = rectAux;
        spaceShipBoundingSphere.guiTexture.pixelInset = rectAux;
				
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

        //Texture2D asteroidTexture = (Texture2D)spaceShip.guiTexture.texture;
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
                spaceShipBoundingBox.guiTexture.enabled = true;
                spaceShipBoundingSphere.guiTexture.enabled = false;
            }
            else if (CameraScript.boundingSphereBool)
            {
                spaceShipBoundingBox.guiTexture.enabled = false;
                spaceShipBoundingSphere.guiTexture.enabled = true;
            }
        }
        else
        {
            spaceShipBoundingBox.guiTexture.enabled = false;
            spaceShipBoundingSphere.guiTexture.enabled = false;
        }		
		
		if(!CameraScript.startMovement)
		{
			return;
		}
		
        float amtToMove;

        rectAux = spaceShip.guiTexture.pixelInset;

        float spaceShipLeft = spaceShip.guiTexture.pixelInset.x;
        float spaceShipRight = spaceShip.guiTexture.pixelInset.x + spaceShip.guiTexture.pixelInset.width;
        float spaceShipTop = spaceShip.guiTexture.pixelInset.y + spaceShip.guiTexture.pixelInset.height;
        float spaceShipBottom = spaceShip.guiTexture.pixelInset.y;
		
		if (spaceShipLeft < 0)
        {
            rectAux.x = 0;
            direction.x = direction.x * -1;
        }
        else if (spaceShipRight > xLimit)
        {
            rectAux.x = xLimit - spaceShip.guiTexture.pixelInset.width;
            direction.x = direction.x * -1;
        }

        if (spaceShipBottom < 0)
        {
            rectAux.y = 0;
            direction.y = direction.y * -1;
        }
        else if (spaceShipTop > yLimit)
        {
            rectAux.y = yLimit - spaceShip.guiTexture.pixelInset.height;
            direction.y = direction.y * -1;
        }
		
		amtToMove = direction.x * speed * Time.deltaTime;
        rectAux.x += amtToMove;
        amtToMove = direction.y * speed * Time.deltaTime;
        rectAux.y += amtToMove;        
                                
        spaceShip.guiTexture.pixelInset = rectAux;
        spaceShipBoundingBox.guiTexture.pixelInset = rectAux;
        spaceShipBoundingSphere.guiTexture.pixelInset = rectAux;

        //amtToMove = Input.GetAxisRaw("Horizontal") * playerSpeed * Time.deltaTime;
        //rectAux.x += amtToMove;
        
        //if(spaceShipLeft < 0)
        //{
        //    rectAux.x = 0;
        //}
        //else if (spaceShipRight > xLimit)
        //{
        //    rectAux.x = xLimit - spaceShip.guiTexture.pixelInset.width;
        //}

        //amtToMove = Input.GetAxisRaw("Vertical") * playerSpeed * Time.deltaTime;
        //rectAux.y += amtToMove;

        //if(spaceShipBottom < 0)
        //{
        //    rectAux.y = 0;
        //}
        //else if (spaceShipTop > yLimit)
        //{
        //    rectAux.y = yLimit - spaceShip.guiTexture.pixelInset.height;
        //}

        //rectAuxBB = spaceShipBoundingBox.guiTexture.pixelInset;
        //rectAuxBB.center = rectAux.center;
        //spaceShip.guiTexture.pixelInset = rectAux;
        //spaceShipBoundingBox.guiTexture.pixelInset = rectAuxBB;
        //spaceShipBoundingSphere.guiTexture.pixelInset = rectAux;

        //Texture2D texture = (Texture2D)spaceShip.texture;
        //Color colorTexture = texture.GetPixel(Mathf.FloorToInt(spaceShip.pixelInset.center.x - spaceShip.pixelInset.x), Mathf.FloorToInt(spaceShip.pixelInset.center.y - spaceShip.pixelInset.y));
        //Debug.Log("getPixel(" + Mathf.FloorToInt(spaceShip.pixelInset.center.x - spaceShip.pixelInset.x) + "," + Mathf.FloorToInt(spaceShip.pixelInset.center.y - spaceShip.pixelInset.y) + ")");
        //Debug.Log("Center(" + Mathf.FloorToInt(spaceShip.pixelInset.center.x) + "," + Mathf.FloorToInt(spaceShip.pixelInset.center.y) + ")");
        //Debug.Log("Color -> R=" + colorTexture.r + " G=" + colorTexture.g + " B=" + colorTexture.b + "Alpha -> " + colorTexture.a);
        
        selfObject = spaceShip;
        selfBoundingBox = spaceShipBoundingBox;
        selfBoundingSphere = spaceShipBoundingSphere;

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
