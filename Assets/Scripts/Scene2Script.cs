using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System;

public class Scene2Script : MonoBehaviour {

	public GameObject asteroid;
	public GameObject spaceShip;
	public GameObject redDragon;
	public GameObject yellowTriangle;
	public static StreamWriter collisionLog;
	public static StreamWriter traceLog;		
	private static StreamWriter frameLog;
	public static DateTime data;
	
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
	private int objectType1 = 0;
	private int objectType2 = 0;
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
	//public static Dictionary<int,GameObject> asteroidList = new Dictionary<int,GameObject> ();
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
		maxMenuLevel = 4;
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
			//trace("OnMenu");
			UpdateOnMenu ();
			//trace ("depois do onMenu");
		} 
		else 
		{
			//trace ("antes do UpdateAfterMenu");
			UpdateAfterMenu ();
			//trace ("depois do UpdateAfterMenu");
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
				objectType1 = menuLevel;
				menuLevel = 1;
				maxMenuLevel = 4;
				break;
				
			case 2:
				objectType2 = menuLevel;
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
		//trace ("entrou no UpdatAfterMenu");
		if (Input.GetKeyDown (KeyCode.Return)) 
		{
			startMovement = true;	
		}
		//trace ("collisionType = " + collisionType);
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

		//trace("antes do if");

		if(!alreadyDone)
		{
			trace("dentro do if");
			trace("Object Type 1: " + objectType1);
			trace("Object Type 2: " + objectType2);
			for(int x = 0; x < 2; x++)
			{
				int objectType = 0;

				if(x == 0)
				{
					objectType = objectType1;
				}
				else if(x == 1)
				{
					objectType = objectType2;
				}

				trace("Object Type: " + objectType);

				//Asteroids instantiation
				if (objectType == 1) 
				{
					//trace ("entrou no objectType = 1");
					Vector3 position = new Vector3 (0, 0, 0); 
					trace ("antes do Instantiate");
					Instantiate (asteroid, position, Quaternion.identity);
					trace ("depois do Instantiate");
				}
				
				//Spaceships stantiation
				if (objectType == 2) 
				{
					Vector3 position = new Vector3 (0, 0, 0);		
					Instantiate (spaceShip, position, Quaternion.identity);
				}
				
				//Red Dragons stantiation
				if (objectType == 3) 
				{
					Vector3 position = new Vector3 (0, 0, 0);		
					Instantiate (redDragon, position, Quaternion.identity);
				}
				
				//Yellow Triangles instantiation
				if (objectType == 4) 
				{
					Vector3 position = new Vector3 (0, 0, 0);		
					Instantiate (yellowTriangle, position, Quaternion.identity);
				}
			}
		}

		alreadyDone = true;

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
			Application.LoadLevel("Scene2");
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
			GUI.Label (new Rect (280, 130, 320, 20), "Choose Object 1:");
			GUI.Label (new Rect (280, 150, 320, 20), "1 - Asteroid");
			GUI.Label (new Rect (280, 170, 320, 20), "2 - Ship");
			GUI.Label (new Rect (280, 190, 320, 20), "3 - Red Dragon");
			GUI.Label (new Rect (280, 210, 320, 20), "4 - Yellow Triangle");
			break;
		
		case 2:
			GUI.Label (new Rect (280, 130, 320, 20), "Choose Object 2:");
			GUI.Label (new Rect (280, 150, 320, 20), "1 - Asteroid");
			GUI.Label (new Rect (280, 170, 320, 20), "2 - Ship");
			GUI.Label (new Rect (280, 190, 320, 20), "3 - Red Dragon");
			GUI.Label (new Rect (280, 210, 320, 20), "4 - Yellow Triangle");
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
		switch (objectType1) 
		{
		case 1:
			GUI.Label (new Rect (10, 10, 200, 20), "Object 1: Asteroid");
			//GUI.Label (new Rect (300, 10, 320, 20), "Number of Asteroids:" + asteroidCount);
			break;
			
		case 2:
			GUI.Label (new Rect (10, 10, 200, 20), "Object 1: Ship");
			//GUI.Label (new Rect (300, 10, 320, 20), "Number of Ships:" + shipCount);
			break;
			
		case 3:
			GUI.Label (new Rect (10, 10, 200, 20), "Object 1: Red Dragon");
			//GUI.Label (new Rect (300, 10, 320, 20), "Number of Red Dragons:" + redDragonCount);
			break;
			
		case 4:
			GUI.Label (new Rect (10, 10, 200, 20), "Object 1: Yellow Triangle");
			//GUI.Label (new Rect (300, 10, 320, 20), "Number of Yellow Triangles:" + yellowTriangleCount);
			break;
		}

		switch (objectType2) 
		{
		case 1:
			GUI.Label (new Rect (10, 30, 200, 20), "Object 2: Asteroid");
			//GUI.Label (new Rect (300, 10, 320, 20), "Number of Asteroids:" + asteroidCount);
			break;
			
		case 2:
			GUI.Label (new Rect (10, 30, 200, 20), "Object 2: Ship");
			//GUI.Label (new Rect (300, 10, 320, 20), "Number of Ships:" + shipCount);
			break;
			
		case 3:
			GUI.Label (new Rect (10, 30, 200, 20), "Object 2: Red Dragon");
			//GUI.Label (new Rect (300, 10, 320, 20), "Number of Red Dragons:" + redDragonCount);
			break;
			
		case 4:
			GUI.Label (new Rect (10, 30, 200, 20), "Object 2: Yellow Triangle");
			//GUI.Label (new Rect (300, 10, 320, 20), "Number of Yellow Triangles:" + yellowTriangleCount);
			break;
		}
		
		//GUI.Label (new Rect (10, 30, 200, 20), "Number of Objects: " + numberOfObjects);
		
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
			GUI.Label (new Rect (300, 400, 200, 20), "PRESS \"ENTER\" TO START");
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
		//writeLog(" Number of Collisions = " + collisionCount);
		collisionLog.Close();
		traceLog.Close();
		frameLog.Close();
	} 
}
