using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentManager : MonoBehaviour
{
    public EquipmentSO wandSO;
    public EquipmentSO hatSO;
    public EquipmentSO armorSO;
    public EquipmentSO bootsSO;

    public Equipment wand;
    public Equipment hat;
    public Equipment armor;
    public Equipment boots;

    public float wandTimer;
    public float hatTimer;
    public float armorTimer;
    public float bootsTimer;

    private PlayerUI playerUI;
    private GameObject owner;

    public bool autocastWand = false;

    public float bootsRequiredDistance = 2f;
    public float armorRequiredDamage = 1f;

    //subscribe to input events
    void OnEnable()
    {
        InputManager.Instance.OnCastSpell += Cast;
    }
    void OnDisable()
    {
        InputManager.Instance.OnCastSpell -= Cast;
    }

    // Start is called before the first frame update
    void Start()
    {
        playerUI = gameObject.GetComponent<PlayerUI>(); //for manual casting
        owner = gameObject;

        wand = new Equipment(wandSO, owner);
        hat = new Equipment(hatSO, owner);
        armor = new Equipment(armorSO, owner);
        boots = new Equipment(bootsSO, owner);

        wandTimer = wand.cooldownTime;
        hatTimer = hat.cooldownTime;
        armorTimer = armor.cooldownTime;
        bootsTimer = boots.cooldownTime;
    }

    // Update is called once per frame
    void Update()
    {
        wandTimer -= Time.deltaTime;
        hatTimer -= Time.deltaTime;
        armorTimer -= Time.deltaTime;
        bootsTimer -= Time.deltaTime;

        if (autocastWand)
        {
            Cast();
        }
    }

    public void UpdateSpells(Equipment equipment, List<ItemWrapper> spells)
    {
        if (equipment == null)
        {
            Debug.LogWarning("trying to update spells on a null equipment");
            return;
        }

        equipment.spells = spells;
    }

    void Cast()
    {
        if (wandTimer <= 0f)
        {
            wand.Cast();
            wandTimer = wand.cooldownTime;
        }
    }

    public float damageTaken = 0f;
    public void TookDamage(float damage)
    {
        damageTaken += damage;

        if(damageTaken >= armorRequiredDamage && armorTimer <= 0f)
        {
            armor.Cast();
            damageTaken = 0f;
            armorTimer = armor.cooldownTime;
        }
    }

    public float distanceMoved = 0f;
    public void UpdateDistanceMoved(float dist)
    {
        distanceMoved += dist;

        if (distanceMoved >= bootsRequiredDistance && bootsTimer <= 0f)
        {
            boots.Cast();
            distanceMoved = 0f;
            bootsTimer = boots.cooldownTime;
        }
    }

    public void EnemyKilled()
    {
        if (hatTimer <= 0f)
        {
            hat.Cast();
            hatTimer = hat.cooldownTime;
        }
    }

}
