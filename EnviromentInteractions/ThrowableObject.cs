using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThrowableObject : MonoBehaviour
{
    public Rigidbody rb;
    public float airRequirements, knockbackMod = 0;
    Vector3 enemyCoord;
    Collider[] otherCollisions;
    int otherCollSum;
    bool hasCollisions;
    public bool canDamage;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        otherCollisions = new Collider[10];
        hasCollisions = false;
        canDamage = false;
        otherCollSum = 0;
    }

    void Update()
    {
        canDamage = rb.linearVelocity.magnitude > 0.5f;
    }

    public void AdjustKnockback(float knockback, Vector3 spellCoordinates, Vector3 spellStartPos)
    {
        hasCollisions = false;
        rb.constraints = RigidbodyConstraints.None;
        transform.rotation = Quaternion.identity;

        float spellK = (spellStartPos.z - spellCoordinates.z) / (spellStartPos.x - spellCoordinates.x);
        float spellB = spellCoordinates.z - spellK * spellCoordinates.x;

        Vector3 spellDir = (spellCoordinates - spellStartPos).normalized;
        float angle = AngleCosCalculations(spellDir, 0);

        Vector3 knockbackDir = angle < 31 ? transform.InverseTransformPoint(enemyCoord).normalized : transform.InverseTransformPoint(spellDir).normalized;

        rb.AddForce(knockbackDir * knockback * knockbackMod, ForceMode.Impulse);
    }

    float FindNearestEnemy(int recursionNum)
    {
        Collider[] colliders;
        float nearestEnemy = 0;
        int nearestIndex = 0, index = 0;
        bool firstIf = true;
        float distance = 0;
        Vector3 objCoord = transform.position;
        objCoord.y = 0;
        Vector3 enCoord;

        if (!hasCollisions)
        {
            hasCollisions = true;
            colliders = Physics.OverlapSphere(transform.position, 20);
            foreach (Collider coll in colliders)
            {
                if (coll.CompareTag("Enemy"))
                {
                    enCoord = coll.transform.position; enCoord.y = 0;
                    distance = Vector3.Distance(objCoord, enCoord);
                    if (firstIf) { nearestEnemy = distance; nearestIndex = index; firstIf = false; }
                    if (nearestEnemy > distance) { nearestEnemy = distance; nearestIndex = index; }
                }
                index++;
            }
            int otherIndex = 0;
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i].CompareTag("Enemy") && nearestIndex != i)
                {
                    if (otherCollisions.Length == i) return -1;
                    otherCollSum++;
                    otherCollisions[otherIndex++] = colliders[i];
                }
            }
            enemyCoord = colliders[nearestIndex].transform.position; enemyCoord.y = 0;
            return nearestEnemy;
        }
        else
        {
            foreach (Collider coll in otherCollisions)
            {
                if (coll && coll.CompareTag("Enemy"))
                {
                    enCoord = coll.transform.position; enCoord.y = 0;
                    distance = Vector3.Distance(objCoord, enCoord);
                    if (firstIf) { nearestEnemy = distance; nearestIndex = index; firstIf = false; }
                    if (nearestEnemy > distance) { nearestEnemy = distance; nearestIndex = index; }
                }
                index++;
            }
            if (otherCollisions[nearestIndex]) enemyCoord = otherCollisions[nearestIndex].transform.position;
            return otherCollisions[nearestIndex] ? nearestEnemy : -1;
        }
    }

    float AngleCosCalculations(Vector3 knockbackWorld, int recursionNum)
    {
        float sideC = FindNearestEnemy(recursionNum);
        if (sideC == 0) return AngleCosCalculations(knockbackWorld, ++recursionNum);
        if (sideC < 0) return 180;
        knockbackWorld.y = 0;
        Vector3 objCoord = transform.position; objCoord.y = 0;
        float sideB = Vector3.Distance(objCoord, knockbackWorld);
        float sideA = Vector3.Distance(knockbackWorld, enemyCoord);
        float cosA = (sideB * sideB + sideC * sideC - sideA * sideA) / (2 * sideC * sideB);
        float arcCosA = Mathf.Acos(cosA);
        float angle = arcCosA * (180 / Mathf.PI);
        if (angle > 31) angle = AngleCosCalculations(knockbackWorld, ++recursionNum);
        return angle;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && canDamage)
        {
            ContactPoint contact = collision.contacts[0];
            Vector3 dir = (contact.point - transform.position).normalized;
            rb.AddForce(-dir * 5, ForceMode.Impulse);
            collision.gameObject.GetComponent<MonsterStats>().TakeDamage(rb.linearVelocity.magnitude * 3);
        }
    }
}
