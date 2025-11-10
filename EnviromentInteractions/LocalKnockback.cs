using UnityEngine;

public class LocalKnockback : MonoBehaviour
{
    public GameObject[] parts;

    public void PartsKnockback(float knockStrength, bool isBurning, float damage)
    {
        Vector3 dir;

        for (int i = 0; i < parts.Length; i++)
        {
            if (isBurning)
            {
                parts[i].GetComponent<ObjectBurning>().ActivateBurning();
            }

            dir = parts[i].transform.localPosition.normalized;
            parts[i].GetComponent<VelocityDamage>().SetDamage(damage);
            parts[i].GetComponent<Rigidbody>().AddForce(dir * knockStrength, ForceMode.Impulse);
        }
    }
}
