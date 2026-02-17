using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System;

public class CameraScript : MonoBehaviour
{
    
	public GameObject asteroid;
	public GameObject spaceShip;
	public GameObject redDragon;
	public GameObject yellowTriangle;
	public static GameObject spaceShip1;
	public static StreamWriter collisionLog;
	public static StreamWriter traceLog;
	public static DateTime data;	
	private static StreamWriter frameLog;
    
	//private bool debug = false;
	public static bool boudingBoxBool;
	public static bool boundingSphereBool;
	public static bool pixelPerfect;
	public static bool pixelPerfect2;
	public static bool visible;
	public static bool collision;
	public static bool startMovement;
	public static bool allObjects;
	public static int asteroidCount;
	public static int shipCount;
	public static int redDragonCount;
	public static int yellowTriangleCount;
	public static int objectCount;
	public static int collisionCount;
	//public static int positionXAdjust;
	public static int indexInLine;
	public static int lineFix;
	public static int lineSpace;
	public static int lineOrientation;
	public static int lineLevel;
	public static int currentLine;
	
	private bool onMenu;
	private int menuLevel = 1;
	private int maxMenuLevel;
	private int menuStage = 1;
	private int startStage;
	private int cursorAux;
	private int objectType;
	private int numberOfObjects;
	//private int currentLine;
	private int collisionType;
	private int showBoundingBorder;
	//private bool lineDrawed;
	private float nextSec;
	private float frameCount;
	private float lastFrameCount;
	private float lastFPS;
	//private float lineDrawTime;
	private int seconds;
	public static int objectsInLine;
	private bool alreadyDone;

	//public static HashSet<GameObject> asteroidList = new HashSet<GameObject>();
	public static Dictionary<int,GameObject> asteroidList = new Dictionary<int,GameObject> ();
	public static Dictionary<int,CollisionObject> objectsList; //= new Dictionary<int,CollisionObject> ();
    
	// Use this for initialization
	void Start ()
	{        
		objectsList = new Dictionary<int,CollisionObject> ();
		visible = false;
		collision = false;
		boudingBoxBool = true;
		boundingSphereBool = false;
		pixelPerfect = false;
		pixelPerfect2 = false;
		startMovement = false;
		allObjects = false;
		alreadyDone = false;
		asteroidCount = 0;
		objectCount = 0;
		shipCount = 0;
		
		onMenu = true;
		maxMenuLevel = 5;
		startStage = 5;
		//lineDrawed = false;
		
		nextSec = 1;
		seconds = 0;
		frameCount = 0;
		collisionCount = 0;
		lastFrameCount = 0;
		lastFPS = 0;
		currentLine = 1;
		//lineDrawTime = 0;
		lineLevel = 1;
		
		
		//Vector3 position = new Vector3(0, 0, 0);
		//shipCount++;
		//objectCount++;
		//spaceShip1 = (GameObject) Instantiate(spaceShip, position, Quaternion.identity);
		//spaceShip1 = spaceShip;

		//Criar diretório e arquivos no Windows
		//if(!System.IO.Directory.Exists(@"C:\Unity Logs"))
		//{
		//	System.IO.Directory.CreateDirectory(@"C:\Unity Logs");
		//}
		//collisionLog = new StreamWriter(@"C:\Unity Logs\LogCollisionDetection(" + DateTime.Now.ToString("yyyy-MM-dd  HH-mm-ss") + ").txt", false);
		//traceLog = new StreamWriter(@"C:\Unity Logs\Audit(" + DateTime.Now.ToString("yyyy-MM-dd  HH-mm-ss") + ").txt", false);
		//frameLog = new StreamWriter(@"C:\Unity Logs\FrameLog(" + DateTime.Now.ToString("yyyy-MM-dd  HH-mm-ss") + ").txt", false);
        
		//Crir diretório e arquivos no MacOS
		if(!System.IO.Directory.Exists(@"/Users/MF/documents/Unity Logs/"))
		{
			System.IO.Directory.CreateDirectory(@"/Users/MF/documents/Unity Logs/");
		}
		collisionLog = new StreamWriter (@"/Users/MF/documents/Unity Logs/LogCollisionDetection(" + DateTime.Now.ToString ("yyyy-MM-dd  HH-mm-ss") + ").txt", false);
		traceLog = new StreamWriter (@"/Users/MF/documents/Unity Logs/Audit(" + DateTime.Now.ToString ("yyyy-MM-dd  HH-mm-ss") + ").txt", false);
		frameLog = new StreamWriter (@"/Users/MF/documents/Unity Logs/FrameLog(" + DateTime.Now.ToString ("yyyy-MM-dd  HH-mm-ss") + ").txt", false);

		writeLog (" ********** PROGRAM STARTED **********");
	}
	
	// Update is called once per frame
	void Update ()
	{
		if (onMenu) 
		{
			UpdateOnMenu ();
		} 
		else 
		{
			UpdateAfterMenu ();
		}
	}
	
	void UpdateOnMenu ()
	{
		if (Input.GetKeyDown (KeyCode.DownArrow) || Input.GetKeyDown (KeyCode.RightArrow)) 
		{
			if (menuLevel != maxMenuLevel) 
			{
				menuLevel++;
			}
		}
		
		if (Input.GetKeyDown (KeyCode.UpArrow) || Input.GetKeyDown (KeyCode.LeftArrow)) 
		{
			if (menuLevel != 1) 
			{
				menuLevel--;
			}
		}

		if(Input.GetKeyDown (KeyCode.Escape))
		{
			Application.LoadLevel("MainMenu");
		}
		
		if (Input.GetKeyDown (KeyCode.Return)) 
		{
			switch (menuStage) 
			{
				case 1:
				objectType = menuLevel;
				menuLevel = 1;
				if(objectType == 1 || objectType == 4)
				{
					maxMenuLevel = 6;
				}
				else if(objectType == 5)
				{
					maxMenuLevel = 1;
					allObjects = true;
				}
				else
				{
					maxMenuLevel = 4;
				}
				break;
				
				case 2:
					switch (menuLevel)
					{
						case 1:
						numberOfObjects = 10;
						break;
					
						case 2:
						numberOfObjects = 20;
						break;
					
						case 3:
						numberOfObjects = 30;
						break;
						
						case 4:
						numberOfObjects = 40;
						break;
					
						case 5:
						numberOfObjects = 50;
						break;
						
						case 6:
						numberOfObjects = 60;
						break;
					}
				
					if(allObjects)
					{
						numberOfObjects = 36;
					}
					menuLevel = 1;
					maxMenuLevel = 4;					
				break;
				
				case 3:
					collisionType = menuLevel;
					menuLevel = 1;
					maxMenuLevel = 2;
				break;
				
				case 4:
					showBoundingBorder = menuLevel;
				    if(showBoundingBorder == 1)
					{
						visible = true;
					}
					else if(showBoundingBorder == 2)
					{
						visible = false;
					}
				break;
			}
			
			menuStage++;
			
			
			if (menuStage == startStage)
			{
				onMenu = false;
			}
		}
		
	}
	
	void UpdateAfterMenu ()
	{
		if (Input.GetKeyDown (KeyCode.Return)) 
		{
			startMovement = true;	
		}
		
		//AABB
		if (collisionType == 1) 
		{
			boudingBoxBool = true;
			boundingSphereBool = false;
			pixelPerfect = false;
			pixelPerfect2 = false;
		}
		
		//Bounding Sphere
		if (collisionType == 2) 
		{
			boudingBoxBool = false;
			boundingSphereBool = true;
			pixelPerfect = false;
			pixelPerfect2 = false;
		}
		
		
		//AABB + Pixel Perfect
		if (collisionType == 3) 
		{
			boudingBoxBool = true;
			boundingSphereBool = false;
			pixelPerfect = true;
			pixelPerfect2 = false;
		}
		
		//Bounding Sphere + Pixel Perfect
		if (collisionType == 4) 
		{
			boudingBoxBool = false;
			boundingSphereBool = true;
			pixelPerfect = false;
			pixelPerfect2 = true;
		}
		
		//Asteroids instantiation
		if (objectType == 1) 
		{
			//trace ("entrou no objectType = 1");
			Vector3 position;
			//trace("Number of Objects = " + numberOfObjects);
			//trace("Number of Objects / 5 = " + numberOfObjects/5);
			
			//if(Time.time > lineDrawTime && currentLine <= numberOfObjects/5)
			if(currentLine <= numberOfObjects/5)
			{					
				indexInLine = 0;
				//if(currentLine % 2 == 0)				
				//{
				//	lineFix = 3;
					//objectsInLine = 20;
				//}
				//else
				//{
					//lineFix = 50;
					//lineSpace = 170;
					//objectsInLine = 19;
				//}
				//trace ("0");
				switch(currentLine % 4)
				{
					case 1:
					//trace ("0.0");
					lineOrientation = 0;
					switch(lineLevel)
					{
						case 1:
						lineFix = 300;
						lineSpace = 40;	
						break;
						
						case 2:
						lineFix = 220;
						lineSpace = 80;	
						break;
						
						case 3:
						lineFix = 140;
						lineSpace = 120;	
						break;
					}					
					break;
					
					case 2:
					//trace ("0.1");
					lineOrientation = 0;
					switch(lineLevel)
					{
						case 1:
						lineFix = 300;
						lineSpace = 40;	
						break;
						
						case 2:
						lineFix = 220;
						lineSpace = 80;	
						break;
						
						case 3:
						lineFix = 140;
						lineSpace = 120;	
						break;
					}
					break;
					
					case 3:
					//trace ("0.2");
					lineOrientation = 1;
					switch(lineLevel)
					{
						case 1:
						lineFix = 220;
						lineSpace = 40;	
						break;
						
						case 2:
						lineFix = 140;
						lineSpace = 80;	
						break;
						
						case 3:
						lineFix = 60;
						lineSpace = 120;	
						break;
					}
					break;
					
					case 0:
					//trace ("0.3");
					lineOrientation = 1;
					switch(lineLevel)
					{
						case 1:
						lineFix = 220;
						lineSpace = 40;	
						break;
						
						case 2:
						lineFix = 140;
						lineSpace = 80;	
						break;
						
						case 3:
						lineFix = 60;
						lineSpace = 120;	
						break;
					}
					lineLevel++;
					break;
				}
				
				objectsInLine = 5;
				for (int j = 0; j < objectsInLine; j++) 
				{
					//trace ("criou asteroid index = " + j + " line = " + currentLine);
					position = new Vector3 (0, 0, 0);   						
					//asteroidCount++;						
					Instantiate (asteroid, position, Quaternion.identity);
				}
				//lineDrawTime = Time.time + 1f;
				//currentLine++;
			}
		}
		
		//Spaceships stantiation
		if (objectType == 2) 
		{
			Vector3 position;
			
			//if(Time.time > lineDrawTime && currentLine <= numberOfObjects)
			if(currentLine <= numberOfObjects/5)
			{		
				indexInLine = 0;
				//if(currentLine % 4 == 0)
				//{
				//	lineFix = 20;
				//	objectsInLine = 11;
				//}
				//else
				//{
				//	lineFix = 60;
				//	objectsInLine = 10;
				//}
				
				int lineFixLevel1_1 = 220;
				int lineFixLevel2_1 = 140;
				int lineFixLevel3_1 = 80;
				int lineSpaceLevel1_1 = 70;
				int lineSpaceLevel2_1 = 110;
				int lineSpaceLevel3_1 = 150;
				
				int lineFixLevel1_2 = 150;
				int lineFixLevel2_2 = 70;
				int lineFixLevel3_2 = 50;
				int lineSpaceLevel1_2 = 70;
				int lineSpaceLevel2_2 = 110;
				int lineSpaceLevel3_2 = 150;
				
				switch(currentLine % 4)
				{
					case 1:
					//trace ("0.0");
											
					lineOrientation = 0;
					switch(lineLevel)
					{
						case 1:
						lineFix = lineFixLevel1_1;
						lineSpace = lineSpaceLevel1_1;	
						break;
						
						case 2:
						lineFix = lineFixLevel2_1;
						lineSpace = lineSpaceLevel2_1;	
						break;
						
						case 3:
						lineFix = lineFixLevel3_1;
						lineSpace = lineSpaceLevel3_1;	
						break;
					}					
					break;
					
					case 2:
					//trace ("0.1");
					lineOrientation = 0;
					switch(lineLevel)
					{
						case 1:
						lineFix = lineFixLevel1_1;
						lineSpace = lineSpaceLevel1_1;	
						break;
						
						case 2:
						lineFix = lineFixLevel2_1;
						lineSpace = lineSpaceLevel2_1;	
						break;
						
						case 3:
						lineFix = lineFixLevel3_1;
						lineSpace = lineSpaceLevel3_1;	
						break;
					}
					break;
					
					case 3:
					//trace ("0.2");
					lineOrientation = 1;
					switch(lineLevel)
					{
						case 1:
						lineFix = lineFixLevel1_2;
						lineSpace = lineSpaceLevel1_2;	
						break;
						
						case 2:
						lineFix = lineFixLevel2_2;
						lineSpace = lineSpaceLevel2_2;	
						break;
						
						case 3:
						lineFix = lineFixLevel3_2;
						lineSpace = lineSpaceLevel3_2;	
						break;
					}
					break;
					
					case 0:
					//trace ("0.3");
					lineOrientation = 1;
					switch(lineLevel)
					{
						case 1:
						lineFix = lineFixLevel1_2;
						lineSpace = lineSpaceLevel1_2;	
						break;
						
						case 2:
						lineFix = lineFixLevel2_2;
						lineSpace = lineSpaceLevel2_2;	
						break;
						
						case 3:
						lineFix = lineFixLevel3_2;
						lineSpace = lineSpaceLevel3_2;	
						break;
					}
					lineLevel++;
					break;
				}
				
				objectsInLine = 5;
				
				for (int j = 0; j < objectsInLine; j++) 
				{
					position = new Vector3 (0, 0, 0);   						
					//asteroidCount++;						
					Instantiate (spaceShip, position, Quaternion.identity);
				}
				//lineDrawTime = Time.time + 1f;
				//currentLine++;
			}
		}
		
		//Red Dragons stantiation
		if (objectType == 3) 
		{
			Vector3 position;
			
			//if(Time.time > lineDrawTime && currentLine <= numberOfObjects)
			if(currentLine <= numberOfObjects/5)
			{		
				indexInLine = 0;
				//if(currentLine % 4 == 0)
				//{
				//	lineFix = 20;
				//	objectsInLine = 11;
				//}
				//else
				//{
				//	lineFix = 60;
				//	objectsInLine = 10;
				//}
				
				int lineFixLevel1_1 = 220;
				int lineFixLevel2_1 = 140;
				int lineFixLevel3_1 = 80;
				int lineSpaceLevel1_1 = 70;
				int lineSpaceLevel2_1 = 110;
				int lineSpaceLevel3_1 = 150;
				
				int lineFixLevel1_2 = 150;
				int lineFixLevel2_2 = 70;
				int lineFixLevel3_2 = 50;
				int lineSpaceLevel1_2 = 70;
				int lineSpaceLevel2_2 = 110;
				int lineSpaceLevel3_2 = 150;
				
				switch(currentLine % 4)
				{
					case 1:
					//trace ("0.0");
											
					lineOrientation = 0;
					switch(lineLevel)
					{
						case 1:
						lineFix = lineFixLevel1_1;
						lineSpace = lineSpaceLevel1_1;	
						break;
						
						case 2:
						lineFix = lineFixLevel2_1;
						lineSpace = lineSpaceLevel2_1;	
						break;
						
						case 3:
						lineFix = lineFixLevel3_1;
						lineSpace = lineSpaceLevel3_1;	
						break;
					}					
					break;
					
					case 2:
					//trace ("0.1");
					lineOrientation = 0;
					switch(lineLevel)
					{
						case 1:
						lineFix = lineFixLevel1_1;
						lineSpace = lineSpaceLevel1_1;	
						break;
						
						case 2:
						lineFix = lineFixLevel2_1;
						lineSpace = lineSpaceLevel2_1;	
						break;
						
						case 3:
						lineFix = lineFixLevel3_1;
						lineSpace = lineSpaceLevel3_1;	
						break;
					}
					break;
					
					case 3:
					//trace ("0.2");
					lineOrientation = 1;
					switch(lineLevel)
					{
						case 1:
						lineFix = lineFixLevel1_2;
						lineSpace = lineSpaceLevel1_2;	
						break;
						
						case 2:
						lineFix = lineFixLevel2_2;
						lineSpace = lineSpaceLevel2_2;	
						break;
						
						case 3:
						lineFix = lineFixLevel3_2;
						lineSpace = lineSpaceLevel3_2;	
						break;
					}
					break;
					
					case 0:
					//trace ("0.3");
					lineOrientation = 1;
					switch(lineLevel)
					{
						case 1:
						lineFix = lineFixLevel1_2;
						lineSpace = lineSpaceLevel1_2;	
						break;
						
						case 2:
						lineFix = lineFixLevel2_2;
						lineSpace = lineSpaceLevel2_2;	
						break;
						
						case 3:
						lineFix = lineFixLevel3_2;
						lineSpace = lineSpaceLevel3_2;	
						break;
					}
					lineLevel++;
					break;
				}
				
				objectsInLine = 5;
				
				for (int j = 0; j < objectsInLine; j++) 
				{
					position = new Vector3 (0, 0, 0);   						
					//asteroidCount++;						
					Instantiate (redDragon, position, Quaternion.identity);
				}
				//lineDrawTime = Time.time + 1f;
				//currentLine++;
			}
		}
		
		//Yellow Triangles instantiation
		if (objectType == 4) 
		{
			//trace ("entrou no objectType = 1");
			Vector3 position;
			//trace("Number of Objects = " + numberOfObjects);
			//trace("Number of Objects / 5 = " + numberOfObjects/5);
			
			//if(Time.time > lineDrawTime && currentLine <= numberOfObjects/5)
			if(currentLine <= numberOfObjects/5)
			{					
				indexInLine = 0;
				//if(currentLine % 2 == 0)				
				//{
				//	lineFix = 3;
					//objectsInLine = 20;
				//}
				//else
				//{
					//lineFix = 50;
					//lineSpace = 170;
					//objectsInLine = 19;
				//}
				//trace ("0");
				switch(currentLine % 4)
				{
					case 1:
					//trace ("0.0");
					lineOrientation = 0;
					switch(lineLevel)
					{
						case 1:
						lineFix = 300;
						lineSpace = 40;	
						break;
						
						case 2:
						lineFix = 220;
						lineSpace = 80;	
						break;
						
						case 3:
						lineFix = 140;
						lineSpace = 120;	
						break;
					}					
					break;
					
					case 2:
					//trace ("0.1");
					lineOrientation = 0;
					switch(lineLevel)
					{
						case 1:
						lineFix = 300;
						lineSpace = 40;	
						break;
						
						case 2:
						lineFix = 220;
						lineSpace = 80;	
						break;
						
						case 3:
						lineFix = 140;
						lineSpace = 120;	
						break;
					}
					break;
					
					case 3:
					//trace ("0.2");
					lineOrientation = 1;
					switch(lineLevel)
					{
						case 1:
						lineFix = 220;
						lineSpace = 40;	
						break;
						
						case 2:
						lineFix = 140;
						lineSpace = 80;	
						break;
						
						case 3:
						lineFix = 60;
						lineSpace = 120;	
						break;
					}
					break;
					
					case 0:
					//trace ("0.3");
					lineOrientation = 1;
					switch(lineLevel)
					{
						case 1:
						lineFix = 220;
						lineSpace = 40;	
						break;
						
						case 2:
						lineFix = 140;
						lineSpace = 80;	
						break;
						
						case 3:
						lineFix = 60;
						lineSpace = 120;	
						break;
					}
					lineLevel++;
					break;
				}
				
				objectsInLine = 5;
				for (int j = 0; j < objectsInLine; j++) 
				{
					//trace ("criou asteroid index = " + j + " line = " + currentLine);
					position = new Vector3 (0, 0, 0);   						
					//asteroidCount++;						
					Instantiate (yellowTriangle, position, Quaternion.identity);
				}
				//lineDrawTime = Time.time + 1f;
				//currentLine++;
			}
		}
		
		if (objectType == 5) 
		{
			Vector3 position;
			//allObjects = true;
			if(!alreadyDone)
			{
				objectsInLine = 8;		
				for (int j = 0; j < objectsInLine; j++) 
				{
					//trace ("criou asteroid index = " + j + " line = " + currentLine);
					position = new Vector3 (0, 0, 0);   						
					//asteroidCount++;						
					Instantiate (spaceShip, position, Quaternion.identity);
				}
				
				for (int j = 0; j < objectsInLine; j++) 
				{
					//trace ("criou asteroid index = " + j + " line = " + currentLine);
					position = new Vector3 (0, 0, 0);   						
					//asteroidCount++;						
					Instantiate (redDragon, position, Quaternion.identity);
				}
				
				objectsInLine = 10;						
				for (int j = 0; j < objectsInLine; j++) 
				{
					//trace ("criou asteroid index = " + j + " line = " + currentLine);
					position = new Vector3 (0, 0, 0);   						
					//asteroidCount++;						
					Instantiate (asteroid, position, Quaternion.identity);
				}
				
				for (int j = 0; j < objectsInLine; j++) 
				{
					//trace ("criou asteroid index = " + j + " line = " + currentLine);
					position = new Vector3 (0, 0, 0);   						
					//asteroidCount++;						
					Instantiate (yellowTriangle, position, Quaternion.identity);
				}
				alreadyDone = true;
			}
		}

		if (Input.GetKeyDown (KeyCode.P)) 
		{
			if (visible) {                
				visible = false;
			} else {
				visible = true;
			}
		}

		if(Input.GetKeyDown (KeyCode.Escape))
		{
			Application.LoadLevel("Scene1");
			writeLog(" Number of Collisions = " + collisionCount);
			collisionLog.Close();
			traceLog.Close();
			frameLog.Close();
		}

		if (Input.GetKeyDown (KeyCode.Alpha1)) 
		{
			boudingBoxBool = true;
			boundingSphereBool = false;
			pixelPerfect = false;
			pixelPerfect2 = false;
		}

		if (Input.GetKeyDown (KeyCode.Alpha2)) 
		{
			boudingBoxBool = false;
			boundingSphereBool = true;
			pixelPerfect = false;
			pixelPerfect2 = false;
		}

		if (Input.GetKeyDown (KeyCode.Alpha3)) 
		{
			boudingBoxBool = true;
			boundingSphereBool = false;
			pixelPerfect = true;
			pixelPerfect2 = false;
		}
        
		if (Input.GetKeyDown (KeyCode.Alpha4)) 
		{
			boudingBoxBool = true;
			boundingSphereBool = false;
			pixelPerfect = false;
			pixelPerfect2 = true;
		}
	}

	public static void writeLog (String textLog)
	{
		collisionLog.WriteLine ("[" + DateTime.Now.ToString ("dd/MM/yyyy HH:mm:ss:fff") + "]" + textLog);
	}
	
	public static void trace (String textLog)
	{
		traceLog.WriteLine ("[" + DateTime.Now.ToString ("dd/MM/yyyy HH:mm:ss:fff") + "]" + textLog);
	}
	
	public static void writeFrameLog (String textLog)
	{
		frameLog.WriteLine ("[" + DateTime.Now.ToString ("dd/MM/yyyy HH:mm:ss:fff") + "]" + textLog);
	}

	void OnGUI ()
	{
		if (onMenu) 
		{
			OnGuiOnMenu ();
		} 
		else 
		{
			OnGuiAfterMenu ();
		}
	}
	
	void OnGuiOnMenu ()
	{
		//Debug.Log("teste");
		GUI.Label (new Rect (280, 90, 320, 20), "MAIN MENU");
		
		switch (menuStage) {
		case 1:
			GUI.Label (new Rect (280, 130, 320, 20), "Choose Object:");
			GUI.Label (new Rect (280, 150, 320, 20), "1 - Asteroid");
			GUI.Label (new Rect (280, 170, 320, 20), "2 - Ship");
			GUI.Label (new Rect (280, 190, 320, 20), "3 - Red Dragon");
			GUI.Label (new Rect (280, 210, 320, 20), "4 - Yellow Triangle");
			GUI.Label (new Rect (280, 230, 320, 20), "5 - All Objects");
			break;
			
		case 2:
			GUI.Label (new Rect (280, 130, 320, 20), "How Many Objects:");
			if(objectType < 5)
			{				
				GUI.Label (new Rect (280, 150, 320, 20), "10");
				GUI.Label (new Rect (280, 170, 320, 20), "20");
				GUI.Label (new Rect (280, 190, 320, 20), "30");
				GUI.Label (new Rect (280, 210, 320, 20), "40");
				if(objectType == 1 || objectType == 4)
				{
					GUI.Label (new Rect (280, 230, 320, 20), "50");
					GUI.Label (new Rect (280, 250, 320, 20), "60");
				}
			}
			else
			{				
				GUI.Label (new Rect (280, 150, 320, 20), "36");
			}
			break;			
			
			
		case 3:
			GUI.Label (new Rect (280, 130, 320, 20), "Which Collision Method:");
			GUI.Label (new Rect (280, 150, 320, 20), "1 - AABB");
			GUI.Label (new Rect (280, 170, 320, 20), "2 - Bounding Sphere");
			GUI.Label (new Rect (280, 190, 320, 20), "3 - AABB + Pixel Perfect");
			GUI.Label (new Rect (280, 210, 320, 20), "4 - Bounding Sphere + Pixel Perfect");
			break;
			
		case 4:
			GUI.Label (new Rect (280, 130, 320, 20), "Show Bounding Border:");
			GUI.Label (new Rect (280, 150, 320, 20), "Yes");
			GUI.Label (new Rect (280, 170, 320, 20), "No");
			break;
		}
		
		cursorAux = 130 + (20 * menuLevel);
		GUI.Label (new Rect (270, cursorAux, 10, 20), ">");
        
	}
	
	void OnGuiAfterMenu ()
	{				
		switch (objectType) {
		case 1:
			GUI.Label (new Rect (10, 10, 200, 20), "Object: Asteroid");
			GUI.Label (new Rect (300, 10, 320, 20), "Number of Asteroids:" + asteroidCount);
			break;
			
		case 2:
			GUI.Label (new Rect (10, 10, 200, 20), "Object: Ship");
			GUI.Label (new Rect (300, 10, 320, 20), "Number of Ships:" + shipCount);
			break;
		
		case 3:
			GUI.Label (new Rect (10, 10, 200, 20), "Object: Red Dragon");
			GUI.Label (new Rect (300, 10, 320, 20), "Number of Red Dragons:" + redDragonCount);
			break;
		
		case 4:
			GUI.Label (new Rect (10, 10, 200, 20), "Object: Yellow Triangle");
			GUI.Label (new Rect (300, 10, 320, 20), "Number of Yellow Triangles:" + yellowTriangleCount);
			break;
		
		case 5:
			GUI.Label (new Rect (10, 10, 200, 20), "Object: All Objects");
			break;
		}
		
		GUI.Label (new Rect (10, 30, 200, 20), "Number of Objects: " + numberOfObjects);
		
		switch (collisionType) {
		case 1:
			GUI.Label (new Rect (10, 50, 200, 20), "Collision Method: AABB");			
			break;
			
		case 2:
			GUI.Label (new Rect (10, 50, 300, 20), "Collision Method: Bounding Sphere");
			break;
			
		case 3:
			GUI.Label (new Rect (10, 50, 300, 20), "Collision Method: AABB + Pixel Perfect");
			break;
		case 4:
			GUI.Label (new Rect (10, 50, 300, 20), "Collision Method: Bounding Sphere + Pixel Perfect");
			break;
		}
		
		switch (showBoundingBorder) {
			case 1:
				GUI.Label (new Rect (10, 70, 200, 20), "Show Bounding Border: Yes");			
			break;
			
			case 2:
				GUI.Label (new Rect (10, 70, 200, 20), "Show Bounding Border: No");
			break;
		}
		
		if(!startMovement)
		{
			GUI.Label (new Rect (300, 280, 200, 20), "PRESS \"ENTER\" TO START");
		}
		else
		{
			if (Time.time > nextSec) 
			{
				frameCount = Time.frameCount - lastFrameCount;			
				if (frameCount != lastFPS) 
				{
					//trace("entrou no if");
					writeFrameLog (" " + frameCount + "fps");
					lastFPS = frameCount;
				}
				lastFrameCount = Time.frameCount;
				
				nextSec = Time.time + 1;
				seconds ++;
			}
		}
		
		GUI.Label (new Rect (10, 90, 200, 20), "FPS: " + frameCount);
		GUI.Label (new Rect (10, 110, 200, 20), "Seconds: " + seconds);
		
		
		
        
		//GUI.Label(new Rect(0, 10, 200, 20), "Type of Collision Detection");
		//GUI.Label(new Rect(10, 30, 150, 20), "1 - AABB");
		//GUI.Label(new Rect(10, 50, 150, 20), "2 - Bounding Sphere");
		//GUI.Label(new Rect(10, 70, 150, 20), "3 - Pixel Perfect");
		//GUI.Label(new Rect(10, 90, 200, 20), "4 - Improved Pixel Perfect");
		
		

		//if (boudingBoxBool && !pixelPerfect && !pixelPerfect2)
		//{
		//    GUI.Label(new Rect(0, 30, 10, 20), ">");
		//}
        
		//if (boundingSphereBool)
		//{
		//    GUI.Label(new Rect(0, 50, 10, 20), ">");
		//}

		//if (pixelPerfect)
		//{
		//    GUI.Label(new Rect(0, 70, 10, 20), ">");
		//}

		//if (pixelPerfect2)
		//{
		//    GUI.Label(new Rect(0, 90, 10, 20), ">");
		//} 
	}

	void OnApplicationQuit ()
	{        
		writeLog(" Number of Collisions = " + collisionCount);
		collisionLog.Close();
		traceLog.Close();
		frameLog.Close();
	}    
}
