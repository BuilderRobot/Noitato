using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileManager : MonoBehaviour
{
    public static ProjectileManager Instance;

    public GameObject ProjectilePrefab;

    public int projIndex = 0;
    
    private Projectile[] projectiles = new Projectile[1000];
    private GameObject player;

    void Start()
    {
        //create projectile pooling array
        for (int i = 0; i < projectiles.Length; i++)
        {
            GameObject newProjectile = Instantiate(ProjectilePrefab, gameObject.transform);
            newProjectile.SetActive(false); //initially inactive
            projectiles[i] = newProjectile.GetComponent<Projectile>();
        }

        player = InventoryManager.Instance.GetPlayer();
    }

    public void ShootProjectile(ProjectileInstance projectileInstance, List<ModifierInstance> modifiers, 
        GameObject owner, bool isPlayerOwner, bool autoaim)
    {
        //get projectile from projectile pool and increment index
        Projectile projectile = projectiles[projIndex];
        projIndex = (projIndex + 1) % projectiles.Length;

        //create instance so modifiers aren't kept between casts
        ProjectileInstance copyInstance = projectileInstance.Copy();

        //apply any collected modifiers
        foreach (ModifierInstance m in modifiers)
        {
            m.ApplyAll(copyInstance);
        }

        Vector2 shootDir;
        Vector2 selfPos = new Vector2(transform.position.x, transform.position.y);
        Enemy closestEnemy = WaveManager.instance.GetNearestEnemy(selfPos);

        if (isPlayerOwner && autoaim == true && closestEnemy != null) //shoot towards nearest enemy
        {
            shootDir = ((Vector2)closestEnemy.transform.position - selfPos).normalized;
        }
        else if (isPlayerOwner) //shoot at the mouse position
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint((Vector2)Input.mousePosition);
            shootDir = (mousePos - selfPos).normalized;
        }
        else //shoot at the player
        {
            shootDir = ((Vector2)player.transform.position - selfPos).normalized;
        }

        Vector3 initialPos = owner.transform.position + (Vector3)shootDir.normalized;

        projectile.Shoot(owner.transform.position, shootDir, copyInstance, owner);

    }

    public void ResetProjectiles()
    {
        for (int i = 0; i < projectiles.Length; i++)
        {
            projectiles[i].Reset();
        }
    }
}
