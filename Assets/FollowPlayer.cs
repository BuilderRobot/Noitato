using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    //optimization timer
    private float timer = 0f;
    private float updateInterval = 0.2f;

    //follow vars
    public float distToDestination;
    private float followSpeed;
    public float distanceToKeep;
    public bool runAway;

    //other vars
    private GameObject player;
    private Rigidbody2D rb;
    public Stats stats;

    //animation
    public Animator animator;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    //called by update function in wave manager
    public void TakePlayer(GameObject p)
    {
        player = p;
        //Debug.Log(player);
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if(timer > updateInterval)
        {
            followSpeed = stats.GetSpeed();
            //reset timer
            timer = 0f;

            //move towards player position
            Vector3 towardsPlayer = player.transform.position - transform.position;
            distToDestination = towardsPlayer.sqrMagnitude - distanceToKeep * distanceToKeep; //use sqrMagnitude to avoid expensive sqrt function

            if (distToDestination > 0) 
            {
                rb.velocity = towardsPlayer.normalized * followSpeed;
            }
            else if(distToDestination < -50 && runAway) //using -50 instead of 0 to prevent wiggling at boundary (also its squared distance)
            {
                rb.velocity = towardsPlayer.normalized * followSpeed * -1; //move in opposite direction
            }
            else
            {
                rb.velocity = Vector2.zero;
            }

            //update animation variables
            animator.SetFloat("PlayerX", towardsPlayer.normalized.x);
            animator.SetFloat("PlayerY", towardsPlayer.normalized.y);
        }
    }
}
