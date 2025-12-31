using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Rigidbody2D projRb;
    private Vector2 resetPos;
    private GameObject owner;

    private ProjectileInstance projectileInstance;

    void Awake()
    {
        projRb = GetComponent<Rigidbody2D>();
        resetPos = new Vector2(0, 50);
    }

    public void Shoot(Vector3 spawnPos, Vector2 shootDir, ProjectileInstance currentInstance, GameObject currentOwner)
    {
        //load data on shoot
        projectileInstance = currentInstance;

        gameObject.SetActive(true); //make active
        owner = currentOwner; //claim owner

        if (projRb == null) Debug.LogWarning("oh no rb");
        if (currentInstance == null) Debug.LogWarning("oh no no instance");

        projRb.velocity = shootDir * currentInstance.speed;

        //color
        gameObject.GetComponent<SpriteRenderer>().color = currentInstance.color;

        //position
        transform.position = spawnPos;

        //lifetime
        Invoke(nameof(Reset), currentInstance.lifetime); // calls Reset function after 'lifetime' seconds
    }

    public void Reset()
    {
        CancelInvoke(); //will cancel pending function calls, like the one at the end of shoot, if pierce capped 

        gameObject.SetActive(false); // deactivate instead of destroying
        projRb.velocity = Vector2.zero; // reset movement
        transform.position = resetPos; // reset to default position 
        owner = null; //reset owner
    }

    //bounce on walls
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == owner) return; //dont hit self

        projectileInstance.bounces -= 1;
        if (projectileInstance.bounces < 0) Reset();
    }

    private HashSet<GameObject> hitEnemies = new HashSet<GameObject>();
    //hit enemies
    //CAREFUL: enemy hitboxes/physics boxes are children of the enemy
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject == owner) return; //dont hit self

        //only hit enemy objects
        Enemy enemy = collision.gameObject.GetComponentInParent<Enemy>();
        if (!enemy) return;

        //dont hit an enemy that was already hit recently
        if (hitEnemies.Contains(enemy.gameObject)) return;

        foreach (StatusEffect effect in projectileInstance.effects)
        {
            if (effect == null) continue; //skip empty effects

            //Apply() works on a gameObject and looks for stats
            effect.Apply(enemy.gameObject, projectileInstance);
        }

        //add enemy to blacklist
        hitEnemies.Add(enemy.gameObject);

        projectileInstance.pierce -= 1;
        if (projectileInstance.pierce < 0) Reset();
    }
}