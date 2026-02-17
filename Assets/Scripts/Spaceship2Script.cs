using UnityEngine;
using System.Collections;

public class Spaceship2Script : CollisionObject 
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
        //index = Scene2Script.asteroidCount;

        selfObject = spaceShip;
        selfBoundingBox = spaceShipBoundingBox;
        selfBoundingSphere = spaceShipBoundingSphere;
        type = "ship";
		Scene2Script.shipCount++;
        index = Scene2Script.shipCount;
		Scene2Script.objectCount++;
        objectIndex = Scene2Script.objectCount;
		

        Scene2Script.objectsList.Add(Scene2Script.objectCount, this);
		
		//selfIndex = Scene2Script.shipCount;
		
		spaceShipBoundingBox = (GameObject)Instantiate(spaceShipBoundingBox, spaceShip.transform.position, Quaternion.identity);
        spaceShipBoundingSphere = (GameObject)Instantiate(spaceShipBoundingSphere, spaceShip.transform.position, Quaternion.identity);

        spaceShipBoundingBox.guiTexture.enabled = false;
        spaceShipBoundingSphere.guiTexture.enabled = false;

        spaceShipBoundingBox.guiTexture.enabled = false;
        spaceShipBoundingSphere.guiTexture.enabled = false;
        rectAux = spaceShip.guiTexture.pixelInset;
        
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
		
        spaceShip.guiTexture.pixelInset = rectAux;
        spaceShipBoundingBox.guiTexture.pixelInset = rectAux;
        spaceShipBoundingSphere.guiTexture.pixelInset = rectAux;
				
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
    void Update()
    {        
		if (Scene2Script.visible)
        {
            if (Scene2Script.boudingBoxBool)
            {
                spaceShipBoundingBox.guiTexture.enabled = true;
                spaceShipBoundingSphere.guiTexture.enabled = false;
            }
            else if (Scene2Script.boundingSphereBool)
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
		
		if(!Scene2Script.startMovement)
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
