using UnityEngine;
using System.Collections;
using System;

public class CollisionMethods2 : MonoBehaviour 
{    
    public static bool collisionDetectionSphere(ref CollisionObject selfObject, ref CollisionObject objectTest)
    {
        //If the distance exceeds the sum, the circles are too far apart to intersect.
        //If the distance is equal to the sum, the circles are touching.
        //If the distance is less than the sum of the radii, the circles intersect.

        double R1 = selfObject.selfBoundingSphere.guiTexture.pixelInset.width / 2;
        double R2 = objectTest.guiTexture.pixelInset.width / 2;
        //Calculate difference between centres	    
        double distX = (selfObject.selfBoundingSphere.guiTexture.pixelInset.x + selfObject.selfBoundingSphere.guiTexture.pixelInset.width / 2) - (objectTest.guiTexture.pixelInset.x + objectTest.guiTexture.pixelInset.width / 2);
        double distY = (selfObject.selfBoundingSphere.guiTexture.pixelInset.y + selfObject.selfBoundingSphere.guiTexture.pixelInset.height / 2) - (objectTest.guiTexture.pixelInset.y + objectTest.guiTexture.pixelInset.height / 2);
        // Get distance with Pythagoras
        double dist = Math.Sqrt((distX * distX) + (distY * distY));
        if (dist <= (R1 + R2))
        {
            if (Scene2Script.pixelPerfect2) //|| Scene2Script.pixelPerfect2)
            {                    
            	if (collisionDetectionPixelPerfect(selfObject, objectTest))
                {
                	selfObject.inCollision = true;
                    objectTest.inCollision = true;                        
                    //if (Scene2Script.pixelPerfect2)
                    //{
                    //    Scene2Script.writeLog(" (Improved Pixel Perfect) " + selfObject.type + " [" + selfObject.index + "] -> " + objectTest.type + "[" + objectTest.index + "]");
                    //}
                    Scene2Script.writeLog(" (Bounding Shepere + Pixel Perfect) " + selfObject.type + " [" + selfObject.index + "] -> " + objectTest.type + "[" + objectTest.index + "]");
                    return true;
                }
            }
			else
            {                
                selfObject.inCollision = true;
                objectTest.inCollision = true;
                Scene2Script.writeLog(" (Bounding Sphere) " + selfObject.type + " [" + selfObject.index + "] -> " + objectTest.type + "[" + objectTest.index + "]");
				return true;
            }    
			return false;
        }
        else
        {
            selfObject.inCollision = false;
			return false;
        }
    }
   
    public static bool collisionDetectionAABB(ref CollisionObject selfObject, ref CollisionObject objectTest)
    {
        //bool returnValue = false;
		float selfObjectLeft = selfObject.selfBoundingBox.guiTexture.pixelInset.x;
        float selfObjectRight = selfObject.selfBoundingBox.guiTexture.pixelInset.x + selfObject.selfBoundingBox.guiTexture.pixelInset.width;
        float selfObjectTop = selfObject.selfBoundingBox.guiTexture.pixelInset.y + selfObject.selfBoundingBox.guiTexture.pixelInset.height;
        float selfObjectBottom = selfObject.selfBoundingBox.guiTexture.pixelInset.y;

        float objectTestLeft = objectTest.selfBoundingBox.guiTexture.pixelInset.x;
        float objectTestRight = objectTest.selfBoundingBox.guiTexture.pixelInset.x + objectTest.selfBoundingBox.guiTexture.pixelInset.width;
        float objectTestTop = objectTest.selfBoundingBox.guiTexture.pixelInset.y + objectTest.selfBoundingBox.guiTexture.pixelInset.height;
        float objectTestBottom = objectTest.selfBoundingBox.guiTexture.pixelInset.y;

        if ((selfObjectBottom > objectTestTop) ||
            (selfObjectTop < objectTestBottom) ||
            (selfObjectLeft > objectTestRight) ||
            (selfObjectRight < objectTestLeft))
        {
            selfObject.inCollision = false;
			return false;
        }
        else
		{           
        	if (Scene2Script.pixelPerfect) //|| Scene2Script.pixelPerfect2)
            {                    
            	if (collisionDetectionPixelPerfect(selfObject, objectTest))
                {
                	selfObject.inCollision = true;
                    objectTest.inCollision = true;                        
                    //if (Scene2Script.pixelPerfect2)
                    //{
                    //    Scene2Script.writeLog(" (Improved Pixel Perfect) " + selfObject.type + " [" + selfObject.index + "] -> " + objectTest.type + "[" + objectTest.index + "]");
                    //}
                    Scene2Script.writeLog(" (AABB + Pixel Perfect) " + selfObject.type + " [" + selfObject.index + "] -> " + objectTest.type + "[" + objectTest.index + "]");
                    return true;
                }
            }
            else
            {
                selfObject.inCollision = true;
                objectTest.inCollision = true;
                Scene2Script.writeLog(" (AABB) " + selfObject.type + " [" + selfObject.index + "] -> " + objectTest.type + "[" + objectTest.index + "]");
				return true;
            }
			
			/*if(returnValue)
			{
				Scene2Script.trace ("Index = " + selfObject.index);
				Scene2Script.trace("Direcao antes = D(" + objectDirection.x + "," + objectDirection.y + ")");
				
				Scene2Script.trace("object[" + selfObject.index + "] left = " + selfObjectLeft);
        		Scene2Script.trace("object[" + selfObject.index + "] right = " + selfObjectRight);
        		Scene2Script.trace("object[" + selfObject.index + "] top = " + selfObjectTop);
        		Scene2Script.trace("object[" + selfObject.index + "] bottom = " + selfObjectBottom);

        		Scene2Script.trace("object[" + objectTest.index + "] left = " + objectTestLeft);
        		Scene2Script.trace("object[" + objectTest.index + "] right = " + objectTestRight);
        		Scene2Script.trace("object[" + objectTest.index + "] top = " + objectTestTop);
        		Scene2Script.trace("object[" + objectTest.index + "] bottom = " + objectTestBottom);
				
				objectDirection.x = objectDirection.x * -1;
				objectDirection.y = objectDirection.y * -1;							
				
				Scene2Script.trace("Direcao depois = D(" + objectDirection.x + "," + objectDirection.y + ")");
			}
			return returnValue;*/
        }
		return false;
    }

    static Rect returnCollisionArea(CollisionObject selfObject, CollisionObject objectTest)
    {
        float selfObjectLeft = selfObject.selfBoundingBox.guiTexture.pixelInset.x;
        float selfObjectRight = selfObject.selfBoundingBox.guiTexture.pixelInset.x + selfObject.selfBoundingBox.guiTexture.pixelInset.width;
        float selfObjectTop = selfObject.selfBoundingBox.guiTexture.pixelInset.y + selfObject.selfBoundingBox.guiTexture.pixelInset.height;
        float selfObjectBottom = selfObject.selfBoundingBox.guiTexture.pixelInset.y;

        float objectTestLeft = objectTest.selfBoundingBox.guiTexture.pixelInset.x;
        float objectTestRight = objectTest.selfBoundingBox.guiTexture.pixelInset.x + objectTest.selfBoundingBox.guiTexture.pixelInset.width;
        float objectTestTop = objectTest.selfBoundingBox.guiTexture.pixelInset.y + objectTest.selfBoundingBox.guiTexture.pixelInset.height;
        float objectTestBottom = objectTest.selfBoundingBox.guiTexture.pixelInset.y;

        Rect collisionArea = new Rect();

        float top;
        float bottom;
        float left;
        float right;
        float height;
        float width;

        if (selfObjectTop < objectTestTop)
        {
            top = selfObjectTop;
        }
        else
        {
            top = objectTestTop;
        }

        if (selfObjectBottom > objectTestBottom)
        {
            bottom = selfObjectBottom;
        }
        else
        {
            bottom = objectTestBottom;
        }

        if (selfObjectLeft > objectTestLeft)
        {
            left = selfObjectLeft;
        }
        else
        {
            left = objectTestLeft;
        }

        if (selfObjectRight < objectTestRight)
        {
            right = selfObjectRight;
        }
        else
        {
            right = objectTestRight;
        }

        height = top - bottom;
        width = right - left;

        collisionArea.Set(left, bottom, width, height);

        return collisionArea;
    }

    static Boolean collisionDetectionPixelPerfect(CollisionObject selfObject, CollisionObject objectTest)
    {
        Rect collisionArea = returnCollisionArea(selfObject, objectTest);
        int left = Mathf.FloorToInt(collisionArea.x);
        //int right = Mathf.FloorToInt(collisionArea.x + collisionArea.width);
        //int top = Mathf.FloorToInt(collisionArea.y + collisionArea.height);
        int bottom = Mathf.FloorToInt(collisionArea.y);

        int leftAsteroid = 0;
        int bottomAsteroid = 0;
        int leftObjectTest = 0;
        int bottomObjectTest = 0;

        if (Mathf.FloorToInt(selfObject.guiTexture.pixelInset.x) == left)
        {
            //leftAsteroid = left;
            leftObjectTest = left - Mathf.FloorToInt(objectTest.guiTexture.pixelInset.x);
        }
        else
        {
            leftAsteroid = left - Mathf.FloorToInt(selfObject.guiTexture.pixelInset.x);
            //leftObjectTest = left;
        }

        if (Mathf.FloorToInt(selfObject.guiTexture.pixelInset.y) == bottom)
        {
            //bottomAsteroid = bottom;
            bottomObjectTest = bottom - Mathf.FloorToInt(objectTest.guiTexture.pixelInset.y);
        }
        else
        {
            bottomAsteroid = bottom - Mathf.FloorToInt(selfObject.guiTexture.pixelInset.y);
            //bottomObjectTest = bottom;
        }

        //Debug.Log("L=" + left + " R=" + right + " T=" + top + " B=" + bottom);
        //Debug.Log("leftAsteroid = " + leftAsteroid + " leftObjectTest = " + leftObjectTest);
        //Debug.Log("bottomAsteroid = " + bottomAsteroid + " bottomObjectTest = " + bottomObjectTest);

        Texture2D asteroidTexture = (Texture2D)selfObject.guiTexture.texture;
        Texture2D objectTestTexture = (Texture2D)objectTest.guiTexture.texture;

        for (int x = 0; x < collisionArea.width; x++)
        {
            for (int y = 0; y < collisionArea.height; y++)
            {
                Color asteroidTextureColor = asteroidTexture.GetPixel(x + leftAsteroid, y + bottomAsteroid);
                Color objectTestTextureColor = objectTestTexture.GetPixel(x + leftObjectTest, y + bottomObjectTest);
                //Debug.Log("Asteroid("+(x - left + leftAsteroid)+","+(y - bottom + bottomAsteroid)+")");
                //Debug.Log("Ship("+(x - left + leftObjectTest)+","+(y - bottom + bottomObjectTest)+")");
                if (asteroidTextureColor.a == 1 && objectTestTextureColor.a == 1)
                {
                    return true;
                }
                //Debug.Log("getPixel(" + Mathf.FloorToInt(spaceShip.pixelInset.center.x - spaceShip.pixelInset.x) + "," + Mathf.FloorToInt(spaceShip.pixelInset.center.y - spaceShip.pixelInset.y) + ")");
                //Debug.Log("Center(" + Mathf.FloorToInt(spaceShip.pixelInset.center.x) + "," + Mathf.FloorToInt(spaceShip.pixelInset.center.y) + ")");
                //Debug.Log("Color -> R=" + colorTexture.r + " G=" + colorTexture.g + " B=" + colorTexture.b + "Alpha -> " + colorTexture.a);
            }
        }

        return false;
    }
}
