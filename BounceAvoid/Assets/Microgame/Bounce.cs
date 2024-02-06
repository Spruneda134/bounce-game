using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bounce : MonoBehaviour
{
    public float SPEED = 12.5f;
    private Vector2 SCREEN_MAX;
    private Vector2 SCREEN_MIN;
    public Vector2 SELF_EXTENTS;
    private Vector2 _velocity = Vector2.zero;
    public float radi = 0.0f;

    private float timer = 0.0f; //after 10 seconds, speeds up

    private ScoreSystem scoreSystem;

    // Start is called before the first frame update
    void Start()
    {
        // get screen size from camera (convert viewport 0,0 and 1,1 to world)
        SCREEN_MAX = Camera.main.ViewportToWorldPoint(new Vector2(1,1));
        SCREEN_MIN = Camera.main.ViewportToWorldPoint(Vector2.zero);

        // get self size from the sprite
        // bounds.extents is the half width/height of the sprite in world units
        SELF_EXTENTS = transform.GetComponent<SpriteRenderer>().sprite.bounds.extents;
        radi = SELF_EXTENTS.x;
        // set starting velocity to random direction with magnitude SPEED
        Vector2 dir = new Vector2(Random.Range(-1.0f, 1.0f),
                                  Random.Range(-1.0f, 1.0f));
        _velocity = dir.normalized * SPEED;

         // Find the ScoreScript in the scene
        scoreSystem = FindObjectOfType<ScoreSystem>();
    }

    // public access to radius for collisions
    public float GetRadius() { return SELF_EXTENTS.x; }

    public void SlowDown(){
        SPEED /= 2.0f;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if(timer > 10 && SPEED < 35){
        SPEED += 1.0f * Time.deltaTime;
        }
        // integrate velocity to update position
        transform.position = transform.position + (Vector3)(_velocity * Time.deltaTime);

        // detect wall collisions and respond
        //right
        if (transform.position.x + SELF_EXTENTS.x > SCREEN_MAX.x) {
            transform.position = (Vector3)new Vector2(SCREEN_MAX.x - SELF_EXTENTS.x, transform.position.y);
            scoreSystem.IncreaseScore(10);
            _velocity = new Vector2(-_velocity.x, _velocity.y).normalized * SPEED;
        }//left
        else if (transform.position.x - SELF_EXTENTS.x < SCREEN_MIN.x) {
            transform.position = (Vector3)new Vector2(SCREEN_MIN.x + SELF_EXTENTS.x, transform.position.y);
            scoreSystem.IncreaseScore(10);
            _velocity = new Vector2(-_velocity.x, _velocity.y).normalized * SPEED;
        }//top
        if (transform.position.y + SELF_EXTENTS.y > SCREEN_MAX.y) {
            transform.position = (Vector3)new Vector2(transform.position.x, SCREEN_MAX.y - SELF_EXTENTS.y);
            scoreSystem.IncreaseScore(10);
             _velocity = new Vector2(_velocity.x, -_velocity.y).normalized * SPEED;
        }//bottom
        else if (transform.position.y - SELF_EXTENTS.y < SCREEN_MIN.y) {
            transform.position = (Vector3)new Vector2(transform.position.x, SCREEN_MIN.y + SELF_EXTENTS.y);
            scoreSystem.IncreaseScore(10);
            _velocity = new Vector2(_velocity.x, -_velocity.y).normalized * SPEED;
        }

    }
}
