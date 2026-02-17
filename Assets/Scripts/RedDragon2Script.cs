using UnityEngine;
using System.Collections;

public class RedDragon2Script : CollisionObject 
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
        //index = Scene2Script.asteroidCount;

        selfObject = redDragon;
        selfBoundingBox = redDragonBoundingBox;
        selfBoundingSphere = redDragonBoundingSphere;
        type = "red dragon";
		Scene2Script.redDragonCount++;
        index = Scene2Script.shipCount;
		Scene2Script.objectCount++;
        objectIndex = Scene2Script.objectCount;
		

        Scene2Script.objectsList.Add(Scene2Script.objectCount, this);
		
		//selfIndex = Scene2Script.shipCount;
		
		redDragonBoundingBox = (GameObject)Instantiate(redDragonBoundingBox, redDragon.transform.position, Quaternion.identity);
        redDragonBoundingSphere = (GameObject)Instantiate(redDragonBoundingSphere, redDragon.transform.position, Quaternion.identity);

        redDragonBoundingBox.guiTexture.enabled = false;
        redDragonBoundingSphere.guiTexture.enabled = false;

        redDragonBoundingBox.guiTexture.enabled = false;
        redDragonBoundingSphere.guiTexture.enabled = false;
        rectAux = redDragon.guiTexture.pixelInset;
		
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
		
        redDragon.guiTexture.pixelInset = rectAux;
        redDragonBoundingBox.guiTexture.pixelInset = rectAux;
        redDragonBoundingSphere.guiTexture.pixelInset = rectAux;
				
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
                redDragonBoundingBox.guiTexture.enabled = true;
                redDragonBoundingSphere.guiTexture.enabled = false;
            }
            else if (Scene2Script.boundingSphereBool)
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
		
		if(!Scene2Script.startMovement)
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
