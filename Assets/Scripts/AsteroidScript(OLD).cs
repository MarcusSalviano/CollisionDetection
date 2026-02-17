using UnityEngine;
using System.Collections;
using System;

public class AsteroidScriptOld : MonoBehaviour {
    public GUITexture asteroid;
    public GUITexture boundingBox;
    public GUITexture boundingSphere;
    public GUITexture boundingBoxShip;
    public GUITexture boundingSphereShip;
    public float speed;
    private Rect rectAux;
    private bool visible;
    private bool collision = false;
    double dist = 0;
    double R1 = 0;
    double R2 = 0;

	// Use this for initialization
	void Start () 
    {
        //boundingBox.enabled = false;
        //boundingSphere.enabled = false;
        rectAux = asteroid.pixelInset;
        rectAux.x = 350;
        rectAux.y = 450;
        asteroid.pixelInset = rectAux;
        //boundingBox.pixelInset = rectAux;
        //boundingSphere.pixelInset = rectAux;
	}
	
	// Update is called once per frame
	void Update () 
    {
        //float amtToMove;
        rectAux = asteroid.pixelInset;        
        
		//amtToMove = -speed * Time.deltaTime;
		//rectAux.y += amtToMove;
                
        asteroid.pixelInset = rectAux;
        boundingBox.pixelInset = rectAux;
        boundingSphere.pixelInset = rectAux;

        if (Input.GetKeyDown(KeyCode.P))
        {
            if (visible)
            {                
                boundingBox.enabled = false;
                boundingSphere.enabled = false;
                visible = false;
            }
            else
            {
                if (CameraScript.boudingBoxBool)
                {
                    boundingBox.enabled = true;
                    boundingSphere.enabled = false;
                }
                else if (CameraScript.boundingSphereBool)
                {
                    boundingBox.enabled = false;
                    boundingSphere.enabled = true;
                }

                visible = true;
            }
        }

        if (Input.GetKeyDown(KeyCode.Alpha1) ||
           Input.GetKeyDown(KeyCode.Alpha2))
        {
            if (visible)
            {
                if (CameraScript.boudingBoxBool)
                {
                    boundingBox.enabled = true;
                    boundingSphere.enabled = false;
                }
                else if (CameraScript.boundingSphereBool)
                {
                    boundingBox.enabled = false;
                    boundingSphere.enabled = true;
                }
            }
        }

        if (CameraScript.boudingBoxBool)
        {
            collisionDetectionBox(boundingBoxShip);
        }

        if (CameraScript.boundingSphereBool)
        {
            collisionDetectionSphere(boundingBoxShip);
        }
	}

    void collisionDetectionBox(GUITexture objectTest)
    {
        //X	Left-most pixel position of the texture.
        //Y	Bottom-most pixel position of the texture.
        //Width	Right-most pixel position of the texture.
        //Height	Top-most pixel position of the texture.
        
        float asteroidLeft   = asteroid.pixelInset.x;
        float asteroidRight  = asteroid.pixelInset.x + asteroid.pixelInset.width;
        float asteroidTop    = asteroid.pixelInset.y + asteroid.pixelInset.height;
        float asteroidBottom = asteroid.pixelInset.y;

        float objectTestLeft   = objectTest.pixelInset.x;
        float objectTestRight  = objectTest.pixelInset.x + objectTest.pixelInset.width;
        float objectTestTop    = objectTest.pixelInset.y + objectTest.pixelInset.height;
        float objectTestBottom = objectTest.pixelInset.y;



        if ((asteroidBottom > objectTestTop)    ||
            (asteroidTop    < objectTestBottom) ||
            (asteroidLeft   > objectTestRight)  ||
            (asteroidRight  < objectTestLeft))
        {
            collision = false;
        }
        else
        {
            collision = true;
        }

    }

    void collisionDetectionSphere(GUITexture objectTest)
    {
        //Vector2 R1 = new Vector2((boundingSphere.pixelInset.x + boundingSphere.pixelInset.width / 2), (boundingSphere.pixelInset.y + boundingSphere.pixelInset.height / 2));
        //Vector2 R2 = new Vector2((objectTest.pixelInset.x + boundingSphere.pixelInset.width / 2), (objectTest.pixelInset.y + boundingSphere.pixelInset.height / 2));
        R1 = boundingSphere.pixelInset.width / 2;
        R2 = objectTest.pixelInset.width / 2; 
        //Calculate difference between centres	    
        double distX = (boundingSphere.pixelInset.x + boundingSphere.pixelInset.width/2) - (objectTest.pixelInset.x + objectTest.pixelInset.width/2);
	    double distY = (boundingSphere.pixelInset.y + boundingSphere.pixelInset.height/2) - (objectTest.pixelInset.y + objectTest.pixelInset.height/2);
	    // Get distance with Pythagoras
        dist = Math.Sqrt((distX * distX) + (distY * distY));
        if (dist <= (R1 + R2))
        {
            collision = true;
        }
        else
        {
            collision = false;
        }

        //If the distance exceeds the sum, the circles are too far apart to intersect.
        //If the distance is equal to the sum, the circles are touching.
        //If the distance is less than the sum of the radii, the circles intersect.
    }

    void OnGUI()
    {
        float asteroidLeft   = asteroid.pixelInset.x;
        float asteroidRight  = asteroid.pixelInset.x + asteroid.pixelInset.width;
        float asteroidTop    = asteroid.pixelInset.y + asteroid.pixelInset.height;
        float asteroidBottom = asteroid.pixelInset.y;

        float objectTestLeft   = boundingBoxShip.pixelInset.x;
        float objectTestRight  = boundingBoxShip.pixelInset.x + boundingBoxShip.pixelInset.width;
        float objectTestTop    = boundingBoxShip.pixelInset.y + boundingBoxShip.pixelInset.height;
        float objectTestBottom = boundingBoxShip.pixelInset.y;

        GUI.Label(new Rect(10, 10, 320, 20), "Asteroid Left:" + asteroidLeft);
        GUI.Label(new Rect(10, 30, 320, 20), "Asteroid Right:" + asteroidRight);
        GUI.Label(new Rect(10, 50, 320, 20), "Asteroid Top:" + asteroidTop);
        GUI.Label(new Rect(10, 70, 320, 20), "Asteroid Bottom:" + asteroidBottom);

        GUI.Label(new Rect(10, 110, 320, 20), "Ship Left:" + objectTestLeft);
        GUI.Label(new Rect(10, 130, 320, 20), "Ship Right:" + objectTestRight);
        GUI.Label(new Rect(10, 150, 320, 20), "Ship Top:" + objectTestTop);
        GUI.Label(new Rect(10, 170, 320, 20), "Ship Bottom:" + objectTestBottom);

        double R3 = R1 + R2;

        GUI.Label(new Rect(10, 210, 320, 20), "dist:" + dist);
        GUI.Label(new Rect(10, 230, 320, 20), "R1 + R2:" + R3);

        if (collision)
        {
            GUI.Label(new Rect(300, 10, 320, 20), "COLLISION DETECTED");
        }
    }
}
