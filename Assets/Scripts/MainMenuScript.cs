using UnityEngine;
using System.Collections;

public class MainMenuScript : MonoBehaviour 
{
	private int menuLevel = 1;
	private int maxMenuLevel = 2;
	private int cursorAux;

	// Use this for initialization
	void Start () 
	{
	
	}
	
	// Update is called once per frame
	void Update () 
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
		
		if (Input.GetKeyDown (KeyCode.Return)) 
		{
			if(menuLevel == 1)
			{
				Application.LoadLevel("Scene1");
			}
			else if(menuLevel == 2)
			{
				Application.LoadLevel("Scene2");
			}
		}		
	}
	
	void OnGUI ()
	{
		//Debug.Log("teste");
		GUI.Label (new Rect (280, 90, 320, 20), "MAIN MENU");
		
	
		GUI.Label (new Rect (280, 130, 320, 20), "Choose Program:");
		GUI.Label (new Rect (280, 150, 320, 20), "1 - Collision Demonstration");
		GUI.Label (new Rect (280, 170, 320, 20), "2 - Collision Test");			
		
		cursorAux = 130 + (20 * menuLevel);
		GUI.Label (new Rect (270, cursorAux, 10, 20), ">");
        
	}
}
