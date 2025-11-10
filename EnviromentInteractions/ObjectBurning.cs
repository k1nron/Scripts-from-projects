using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ObjectBurning : MonoBehaviour
{
    public GameObject fire;
    public float burningTime;
    float originalBurnTime;
    public bool burning = false;
    public float fireRequirements = 0;
    public float fireExpansionArea = 2.5f;
    [SerializeField] private LayerMask fireLayerMask;

    GameObject particle;
    float burnTimer = 0, expansionTimer = 0, fireUpTimer = 0;
    GameObject[] inArea = new GameObject[5];
    int inNum = 0;
    bool playerInArea = false, areaInFire = false;

    void Start()
    {
        originalBurnTime = burningTime;
    }

    void Update()
    {
        if (burning)
        {
            burnTimer += Time.deltaTime;
            expansionTimer += Time.deltaTime;
            if (expansionTimer >= 1)
            {
                expansionTimer = 0;
                FireExpansion();
            }
        }
        if (burnTimer >= burningTime) Destroy(gameObject);

        if (inNum > 0)
        {
            fireUpTimer += Time.deltaTime;
            if (fireUpTimer >= 0.5f)
            {
                if (playerInArea) GetComponent<PlayerStats>().TakeDamage(fireRequirements);
                for (int i = 0; i < 5; i++)
                    if (inArea[i] != null) inArea[i].GetComponent<MonsterStats>().TakeDamage(fireRequirements);
                fireUpTimer = 0;
            }
        }
        else fireUpTimer = 0;
    }

    void OnTriggerEnter(Collider other)
    {
        if (burning && other.CompareTag("Enemy"))
        {
            var mStats = other.GetComponent<MonsterStats>();

            if (other.GetComponent<ElementsOnMonster>().waterTime > 0)
            {
                other.GetComponent<EffectsFromSpell>().DecreaseWaterTimer(1);
                StopBurning();
                return;
            }

            for (int i = 0; i < 5; i++)
                if (inArea[i] == null)
                {
                    mStats.TakeDamage(fireRequirements);
                    inArea[i] = other.gameObject;
                    inNum++;
                    //mStats.burnNum = i;
                    break;
                }
        }
        else if (burning && other.CompareTag("Player"))
        {
            inNum++;
            playerInArea = true;
            other.GetComponent<PlayerStats>().TakeDamage(fireRequirements);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (burning && other.CompareTag("Enemy"))
        {
            //inArea[other.GetComponent<MonsterStats>().burnNum] = null;
            inNum--;
        }
        else if (burning && other.CompareTag("Player"))
        {
            inNum--;
            playerInArea = false;
        }
    }

    void FireExpansion()
    {
        if (areaInFire) return;

        var colliders = Physics.OverlapSphere(transform.position, fireExpansionArea, fireLayerMask);
        int num = 0;

        foreach (var coll in colliders)
        {
            if (coll.gameObject.TryGetComponent<ObjectBurning>(out var objBurn) && objBurn.fireRequirements <= fireRequirements)
            {
                if (objBurn.burning) { num++; continue; }
                objBurn.ActivateBurning();
            }
        }

        if (num == colliders.Length) areaInFire = true;
    }

    public void ActivateBurning()
    {
        if (burning) return;
        particle = Instantiate(fire, transform);
        burning = true;
    }

    public void RedactBurningTime(int waterstat)
    {
        burningTime *= 1 + 0.33f * waterstat;
        if (burningTime - burnTimer >= originalBurnTime - 0.4f) StopBurning();
    }

    public void StopBurning()
    {
        burning = false;
        Destroy(particle);
    }

}
