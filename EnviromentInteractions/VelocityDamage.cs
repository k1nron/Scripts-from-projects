using UnityEngine;

public class VelocityDamage : MonoBehaviour
{
    Rigidbody rb;

    bool canDamage;

    float damage;

    public float damageIncrease = 0;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void SetDamage(float damage)
    {
        this.damage = damage;
    }

    private void Update()
    {
        if (rb.linearVelocity.magnitude > 0)
            canDamage = true;
        else
            canDamage = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        //Debug.Log("part collision name: " + collision.gameObject.name);
        //Debug.Log("Part coll tag " + collision.gameObject.tag);

        if (collision.gameObject.CompareTag("Enemy") && canDamage)
        {

            ContactPoint contact = collision.contacts[0];
            Vector3 dir = (contact.point - transform.position).normalized;
            rb.AddForce(-dir * 5, ForceMode.Impulse);

            collision.gameObject.GetComponent<MonsterStats>().TakeDamage(rb.linearVelocity.magnitude * (damage + damageIncrease) / 2);
            Destroy(gameObject);
        }
    }
}
