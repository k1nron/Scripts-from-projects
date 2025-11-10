using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectInteractionManager : MonoBehaviour
{
    public bool haveParts, knockParts;
    bool isBurning = false;
    public int fireLevel = 1;
    ObjectBurning burningScript;
    InteractibleObjectStats stats;
    ThrowableObject throwableScript;
    DestructionObject destructionScript;

    void Start()
    {
        burningScript = GetComponent<ObjectBurning>();
        stats = GetComponent<InteractibleObjectStats>();
        destructionScript = GetComponent<DestructionObject>();
        throwableScript = GetComponent<ThrowableObject>();
    }

    public void Interaction(float fireCharacteristic, float lightCharacteristic, float airCharacteristic, int waterCharacteristic, Vector3 pos, Vector3 startPos)
    {
        if (airCharacteristic > stats.airRequirments)
        {
            if (knockParts)
                GetComponentInChildren<SummonWallParts>().CreateParts(airCharacteristic, pos);
            else
                throwableScript.AdjustKnockback(airCharacteristic, pos, startPos);
        }

        if (fireLevel > 0 && fireCharacteristic > stats.fireRequirements)
        {
            if (!isBurning)
            {
                burningScript.ActivateBurning();
                isBurning = true;
            }
        }
        else if (fireLevel > 0 && waterCharacteristic >= 1)
        {
            if (waterCharacteristic == fireLevel)
            {
                burningScript.StopBurning();
                isBurning = false;
            }
            else if (waterCharacteristic > fireLevel)
            {
                burningScript.RedactBurningTime(fireLevel - waterCharacteristic);
            }
        }

        if (lightCharacteristic > 0)
        {
            stats.HP -= lightCharacteristic;
            float maxR, lightPer, expR;
            if (stats.HP <= 0 || isBurning)
            {
                if (isBurning) lightCharacteristic *= 1.5f;
                switch (stats.size)
                {
                    case InteractibleObjectStats.Size.Small:
                        maxR = 4f; lightPer = lightCharacteristic / 10; expR = maxR * lightPer;
                        destructionScript.ObjectExplosion(expR, 10, haveParts, isBurning); break;
                    case InteractibleObjectStats.Size.Medium:
                        maxR = 4f; lightPer = lightCharacteristic / 15; expR = maxR * lightPer;
                        destructionScript.ObjectExplosion(expR, 20, haveParts, isBurning); break;
                    case InteractibleObjectStats.Size.Big:
                        maxR = 6f; lightPer = lightCharacteristic / 20; expR = maxR * lightPer;
                        destructionScript.ObjectExplosion(expR, 40, haveParts, isBurning); break;
                }
            }
        }
    }

}
