using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{

    public float speed;
    private Transform target;
    public bool follow, onPoint;
    private Vector2[] positionBox = {new Vector2(0,-1), new Vector2(-12,-1), new Vector2(-24,-1), new Vector2(-24,9), new Vector2(8,-1), new Vector2(0,9), new Vector2(9,9), new Vector2(-8,9), new Vector2(0,19)};
    public Player script;
    private int myLocation, auxLocation; 

    // Start is called before the first frame update
    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        script = FindObjectOfType<Player>();
        follow=false;
        onPoint=true;
        myLocation=2;
    }

    // Update is called once per frame
    void Update()
    {
        reach();
        if(follow){
            onPoint=false;
            transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
        }
        if(!follow && onPoint){
            if(myLocation==2 && (script.location == 3 || script.location == 4))
                transform.position = Vector2.MoveTowards(transform.position, positionBox[2], speed * Time.deltaTime);
            if(myLocation==2 && !(script.location == 3 || script.location == 4))  
                transform.position = Vector2.MoveTowards(transform.position, positionBox[0], speed * Time.deltaTime);
            if(myLocation==3 && script.location == 4)
                transform.position = Vector2.MoveTowards(transform.position, positionBox[3], speed * Time.deltaTime);
            if(myLocation==3 && script.location != 4)
                transform.position = Vector2.MoveTowards(transform.position, positionBox[1], speed * Time.deltaTime);
            if(myLocation==4 && script.location != 4)
                transform.position = Vector2.MoveTowards(transform.position, positionBox[2], speed * Time.deltaTime);
            if(myLocation==1 && script.location == 5)
                transform.position = Vector2.MoveTowards(transform.position, positionBox[4], speed * Time.deltaTime);
            if(myLocation==5 && script.location != 5)
                transform.position = Vector2.MoveTowards(transform.position, positionBox[0], speed * Time.deltaTime);
            if(myLocation==1 && (script.location == 2 || script.location == 3 || script.location == 4) )
                transform.position = Vector2.MoveTowards(transform.position, positionBox[1], speed * Time.deltaTime);
            if(myLocation==1 && (script.location == 6 || script.location == 7 || script.location == 8 || script.location == 9))
                transform.position = Vector2.MoveTowards(transform.position, positionBox[5], speed * Time.deltaTime);
            if(myLocation==6 && script.location == 7)
                transform.position = Vector2.MoveTowards(transform.position, positionBox[6], speed * Time.deltaTime);
            if(myLocation==7 && script.location != 7)
                transform.position = Vector2.MoveTowards(transform.position, positionBox[5], speed * Time.deltaTime);
            if(myLocation==6 && script.location == 8)
                transform.position = Vector2.MoveTowards(transform.position, positionBox[7], speed * Time.deltaTime);
            if(myLocation==8 && script.location != 8)
                transform.position = Vector2.MoveTowards(transform.position, positionBox[5], speed * Time.deltaTime);
            if(myLocation==6 && script.location == 9)
                transform.position = Vector2.MoveTowards(transform.position, positionBox[8], speed * Time.deltaTime);
            if(myLocation==9 && script.location != 9)
                transform.position = Vector2.MoveTowards(transform.position, positionBox[5], speed * Time.deltaTime);                
             if(myLocation==6 && !(script.location == 6 || script.location == 7 || script.location == 8 || script.location == 9))
                transform.position = Vector2.MoveTowards(transform.position, positionBox[0], speed * Time.deltaTime);     
        }

        if(!follow && !onPoint)
        {
            transform.position = new Vector2(0,-1);
            myLocation=1;
            onPoint=true;
        }

        if(target.position.x > transform.position.x)
            transform.localScale = new Vector3(1f, 1f, 1f);
        if(target.position.x < transform.position.x)
            transform.localScale = new Vector3(-1f, 1f, 1f);    
    }

    private void reach()
    {
        if(onPoint && !follow)
        {
            if((Vector2)(transform.position) == positionBox[0])
                myLocation=1;
            if((Vector2)(transform.position) == positionBox[1])
                myLocation=2;
            if((Vector2)(transform.position) == positionBox[2])
                myLocation=3;
            if((Vector2)(transform.position) == positionBox[3])
                myLocation=4;
            if((Vector2)(transform.position) == positionBox[4])
                myLocation=5;
            if((Vector2)(transform.position) == positionBox[5])
                myLocation=6;
            if((Vector2)(transform.position) == positionBox[6])
                myLocation=7;
            if((Vector2)(transform.position) == positionBox[7])
                myLocation=8;
            if((Vector2)(transform.position) == positionBox[8])
                myLocation=9;  
        }
    }

}
