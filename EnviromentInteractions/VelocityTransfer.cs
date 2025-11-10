using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VelocityTransfer : MonoBehaviour
{
    bool transfered;

    void OnCollisionEnter(Collision coll)
    {
        if (transfered) return;

        bool interactible = coll.gameObject.GetComponent<ThrowableObject>() != null;
        bool enemy = coll.gameObject.GetComponent<MonsterStats>() != null;

        if (interactible || enemy)
        {
            transfered = true;
            var rb = GetComponent<Rigidbody>();
            Vector3 velocity = coll.gameObject.GetComponent<Rigidbody>().linearVelocity;
            rb.constraints = RigidbodyConstraints.None;
            rb.AddForce(velocity * 1.2f, ForceMode.Impulse);
            rb.linearVelocity *= 0.7f;
            StartCoroutine(TransferCooldown());
        }
    }

    IEnumerator TransferCooldown()
    {
        yield return new WaitForSeconds(2);
        transfered = false;
    }

}
