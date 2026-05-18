using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{

    public float speed = 4f;
    private Rigidbody2D rb2d;
    private Animator a;
    public int location, points;

    public GameOverScreen gameOverScreen;
    public GameWinScreen gameWinScreen;


    // Start is called before the first frame update
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        a = GetComponent<Animator>();
        location=1;
    }

    // Update is called once per frame
    void Update()
    {
        if(points==5)
            gameWinScreen.SetUp(); 

        Vector3 mov = new Vector3(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical"),
            0
        );

        transform.position = Vector3.MoveTowards(
            transform.position,
            transform.position + mov,
            speed * Time.deltaTime
        );

        float v = Input.GetAxis("Vertical");
        float h = Input.GetAxis("Horizontal");
        if(h > 0.1f)
            transform.localScale = new Vector3(1f, 1f, 1f);
        if(h < -0.1f)
            transform.localScale = new Vector3(-1f, 1f, 1f);
        
        if(h!=0 || v!=0)
            a.SetBool("walking", true);
        else
            a.SetBool("walking", false);
    }

    private void OnTriggerEnter2D(Collider2D other){
        if(other.gameObject.CompareTag("Heart")) {
            points = points + 1; 
            Destroy(other.gameObject);
        }

        if (other.gameObject.CompareTag("Enemy"))
         {
             var EnemyScript = other.GetComponent<EnemyController>();
 
             EnemyScript.follow = true;
         }

        if(other.gameObject.CompareTag("MainPoint")) {
            location=1;
        }
        if(other.gameObject.CompareTag("LeftCorridor")) {
            location=2;
        }
        if(other.gameObject.CompareTag("Living")) {
            location=3;
        }
        if(other.gameObject.CompareTag("Bathroom")) {
            location=4;
        }
        if(other.gameObject.CompareTag("Kitchen")) {
            location=5;
        }
        if(other.gameObject.CompareTag("TopCorridor")) {
            location=6;
        }
        if(other.gameObject.CompareTag("Room1")) {
            location=7;
        }
        if(other.gameObject.CompareTag("Room2")) {
            location=8;
        }
        if(other.gameObject.CompareTag("Library")) {
            location=9;
        }
    }

    private void OnTriggerExit2D(Collider2D other){
        if(other.gameObject.CompareTag("Enemy")) {
            var EnemyScript = other.GetComponent<EnemyController>();
 
             EnemyScript.follow = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            gameOverScreen.SetUp();
        }
    }
}
