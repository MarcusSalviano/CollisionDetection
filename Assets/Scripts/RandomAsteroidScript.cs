using UnityEngine;
using System.Collections;
using System;

public class RandomAsteroidScript : MonoBehaviour 
{
    public GameObject asteroid;
    public GameObject asteroidBoundingBox;
    public GameObject asteroidBoundingSphere;
        
    private Rect rectAux;    
    private float speed = 100;
    private int selfIndex;
    private float x;
    private float y;
    private Vector2 direction;
    private bool collision;
	private bool collisionShip;
    private int xLimit = 1024;
    private int yLimit = 768;
    
	// Use this for initialization
	void Start () 
    {
        collision = false;
        selfIndex = CameraScript.asteroidCount;
        asteroidBoundingBox = (GameObject)Instantiate(asteroidBoundingBox, asteroid.transform.position, Quaternion.identity);
        asteroidBoundingSphere = (GameObject)Instantiate(asteroidBoundingSphere, asteroid.transform.position, Quaternion.identity);

        asteroidBoundingBox.guiTexture.enabled = false;
        asteroidBoundingSphere.guiTexture.enabled = false;
        
        rectAux = asteroid.guiTexture.pixelInset;
        rectAux.x = UnityEngine.Random.Range(0, xLimit-50);
        rectAux.y = UnityEngine.Random.Range(0, yLimit-50);

        asteroid.guiTexture.pixelInset = rectAux;
        asteroidBoundingBox.guiTexture.pixelInset = rectAux;
        asteroidBoundingSphere.guiTexture.pixelInset = rectAux;

        do
        {
            x = (float)UnityEngine.Random.Range(-1, 1);
            y = (float)UnityEngine.Random.Range(-1, 1);
        } while (x == 0 && y == 0);

        direction = new Vector2(x,y);
        
	}
	
	// Update is called once per frame
	void Update () 
    {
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

        for(int i = 1; i <= CameraScript.asteroidList.Count; i++)
        {            
            if (CameraScript.boudingBoxBool)
            {
                if (selfIndex != i)
                {
                    collisionDetectionBox(CameraScript.asteroidList[i],"asteroid");
                }
                collisionDetectionBox(CameraScript.spaceShip1,"ship");
            }

            if (CameraScript.boundingSphereBool)
            {
                if (selfIndex != i)
                {
                    collisionDetectionSphere(CameraScript.asteroidList[i],"asteroid");
                }
                collisionDetectionSphere(CameraScript.spaceShip1,"ship");
            }
			
			if (collision)
            {
                break;
            }
        }
    }

    void collisionDetectionBox(GameObject objectTest, String objectType)
    {
        //X	Left-most pixel position of the texture.
        //Y	Bottom-most pixel position of the texture.
        //Width	Right-most pixel position of the texture.
        //Height	Top-most pixel position of the texture.

        float asteroidLeft = asteroidBoundingBox.guiTexture.pixelInset.x;
        float asteroidRight = asteroidBoundingBox.guiTexture.pixelInset.x + asteroid.guiTexture.pixelInset.width;
        float asteroidTop = asteroidBoundingBox.guiTexture.pixelInset.y + asteroid.guiTexture.pixelInset.height;
        float asteroidBottom = asteroidBoundingBox.guiTexture.pixelInset.y;

        float objectTestLeft = objectTest.guiTexture.pixelInset.x;
        float objectTestRight = objectTest.guiTexture.pixelInset.x + objectTest.guiTexture.pixelInset.width;
        float objectTestTop = objectTest.guiTexture.pixelInset.y + objectTest.guiTexture.pixelInset.height;
        float objectTestBottom = objectTest.guiTexture.pixelInset.y;



        if ((asteroidBottom > objectTestTop) ||
            (asteroidTop < objectTestBottom) ||
            (asteroidLeft > objectTestRight) ||
            (asteroidRight < objectTestLeft))
        {
            //CameraScript.collision = false;
            if(objectType.Equals("ship"))
			{
				collisionShip = false;
			}
			else if(objectType.Equals("asteroid"))
			{
				collision = false;
			}
        }
        else
        {
            //CameraScript.collision = true;
            if(objectType.Equals("ship"))
			{
				collisionShip = true;
			}
			else if(objectType.Equals("asteroid"))
			{
				collision = true;
			}
        }

    }

    void collisionDetectionSphere(GameObject objectTest, String objectType)
    {        
        double R1 = asteroidBoundingSphere.guiTexture.pixelInset.width / 2;
        double R2 = objectTest.guiTexture.pixelInset.width / 2;
        //Calculate difference between centres	    
        double distX = (asteroidBoundingSphere.guiTexture.pixelInset.x + asteroidBoundingSphere.guiTexture.pixelInset.width / 2) - (objectTest.guiTexture.pixelInset.x + objectTest.guiTexture.pixelInset.width / 2);
        double distY = (asteroidBoundingSphere.guiTexture.pixelInset.y + asteroidBoundingSphere.guiTexture.pixelInset.height / 2) - (objectTest.guiTexture.pixelInset.y + objectTest.guiTexture.pixelInset.height / 2);
        // Get distance with Pythagoras
        double dist = Math.Sqrt((distX * distX) + (distY * distY));
        if (dist <= (R1 + R2))
        {
            //CameraScript.collision = true;
             if(objectType.Equals("ship"))
			{
				collisionShip = true;
			}
			else if(objectType.Equals("asteroid"))
			{
				collision = true;
			}
        }
        else
        {
            //CameraScript.collision = false;
            if(objectType.Equals("ship"))
			{
				collisionShip = false;
			}
			else if(objectType.Equals("asteroid"))
			{
				collision = false;
			}
        }

        //If the distance exceeds the sum, the circles are too far apart to intersect.
        //If the distance is equal to the sum, the circles are touching.
        //If the distance is less than the sum of the radii, the circles intersect.
    }

    void OnGUI()
    {
        //GUI.Label(new Rect(10, 10, 320, 20), "Number of Asteroids:" + asteroidCount);

        if (collision)
        {
            //GUI.Label(new Rect(10, 10, 80, 20), "COLLISION DETECTED");

            int aux = selfIndex / 36 ;
            int stringTop = 15 + (15 * (selfIndex - (aux*35)));
            
            int stringLeft = 10 + (aux*30) ;
            GUI.Label(new Rect(stringLeft, stringTop, 80, 20), "-"+selfIndex+"-");                       
        }

        if(collisionShip)
		{
			GUI.Label(new Rect(300, 30, 320, 20), "SHIP COLLISION");
		}
    }
}
