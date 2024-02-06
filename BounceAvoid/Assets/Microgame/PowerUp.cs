using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUp : MonoBehaviour
{
    private float _spawnTimer;
    private Vector2 SCREEN_MAX;
    private Vector2 SCREEN_MIN;
    private Vector2 SELF_EXTENTS;

    public bool spawnedin = false;

    GameObject clockPowerUp;
    public float radi = 0.0f;
            
    private ScoreSystem scoreSystem;

    // bool firstspawn = false;

    // Start is called before the first frame update
     void Start()
    {


        clockPowerUp = GameObject.Find("clockpowerup");
    
        // get screen size from camera (convert viewport 0,0 and 1,1 to world)
        SCREEN_MAX = Camera.main.ViewportToWorldPoint(new Vector2(1,1));
        SCREEN_MIN = Camera.main.ViewportToWorldPoint(Vector2.zero);

        SELF_EXTENTS = (Vector3)transform.GetComponent<SpriteRenderer>().sprite.bounds.extents;
        radi = SELF_EXTENTS.x;
        // start spawn timer and count down
        _spawnTimer = 10.0f;
        scoreSystem = FindObjectOfType<ScoreSystem>();

    }

    public float GetRadius() { return 0.36f; }

    public void Activate() { 

        transform.position = new Vector2(-20, -3);
        spawnedin = false;
        _spawnTimer = 5.0f;

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies) {
        enemy.GetComponent<Bounce>().SlowDown();
        scoreSystem.IncreaseScore(100);
        }
    }

    // Update is called once per frame
    void Update()
    {
        // tick the timer down
        _spawnTimer -= Time.deltaTime;


        if (_spawnTimer <= 0.0f && spawnedin == false) {
            // timer expired, time to spawn if we still have children
                // unparent from this object

                // set position (wall collision code will handle if it's too close to an edge)
                clockPowerUp.transform.position = (Vector3)new Vector2(
                    Random.Range(SCREEN_MIN.x, SCREEN_MAX.x),
                    Random.Range(SCREEN_MIN.y, SCREEN_MAX.y));
                    spawnedin = true;

        }


} 

}