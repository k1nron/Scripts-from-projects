using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DestructionObject : MonoBehaviour
{
    float explosionAriaForEnemies = 2.5f;
    public GameObject parts;

    public void ObjectExplosion(float expR, float damage, bool withParts, bool isBurning)
    {
        float radius = isBurning ? explosionAriaForEnemies * 1.6f : explosionAriaForEnemies;
        Collider[] colliders = Physics.OverlapSphere(transform.position, radius);

        foreach (var coll in colliders)
        {
            Vector3 dir = coll.transform.position - transform.position;
            if (coll.CompareTag("Enemy"))
            {
                coll.GetComponent<Rigidbody>().AddForce(dir.normalized * 1.5f * expR, ForceMode.Impulse);
                if (isBurning) damage *= 0.5f;
                coll.GetComponent<MonsterStats>().TakeDamage(damage);
            }
            else if (coll.CompareTag("Interactionable"))
            {
                coll.GetComponent<Rigidbody>().AddForce(dir.normalized * 1.5f * expR, ForceMode.Impulse);
            }
        }

        if (withParts)
        {
            var prts = Instantiate(parts, transform.position, Quaternion.identity);
            prts.GetComponent<LocalKnockback>().PartsKnockback(expR, isBurning, damage);
            Destroy(gameObject);
        }
    }

}
