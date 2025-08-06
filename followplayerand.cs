using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class followplayerand : MonoBehaviour
{
	// Start is called before the first frame update
   
    [SerializeField]
	private Transform player;

	[SerializeField]
	private float smoothX;
	[SerializeField]
	private float smoothY;

	
	public float minX;
	[SerializeField]
	private float minY;
	
	public float maxX;
	[SerializeField]
	private float maxY;

    [SerializeField]
    private float minXplus;

	void Start()
	{
		player = GameObject.Find("player").transform;
	}

	void FixedUpdate()
	{
		float posX = Mathf.MoveTowards (transform.position.x, player.position.x, smoothX);
		float posY = Mathf.MoveTowards (transform.position.y, player.position.y, smoothY);

		transform.position = new Vector3 (Mathf.Clamp (posX, minX, maxX), Mathf.Clamp (posY, minY, maxY), player.position.z);

	}
     void OnCollisionEnter(Collision hit)
     {

        if (hit.gameObject.name == "wall1")
        {

             minX= minX + minXplus;


        }



    }
}
