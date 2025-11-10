using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractibleObjectStats : MonoBehaviour
{
    public enum Size { Small, Medium, Big }
    public float airRequirments, fireRequirements, HP;
    public Size size;

    public bool CheckHealth() => HP <= 0;
}
