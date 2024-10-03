using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageZone : MonoBehaviour
{
    private float damageTimestamp;
    public float damageInterval = 1;
    public float damage;

    private bool isEnterDamage = false;
    public void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            other.gameObject.SendMessage("OnDamage", damage);
            damageTimestamp = Time.time;
            isEnterDamage = true;
        }
    }

    public void OnTriggerStay(Collider other)
    {
        if (other.tag == "Player" && isEnterDamage && damageTimestamp + damageInterval < Time.time)
        {
            damageTimestamp = Time.time;
            other.gameObject.SendMessage("OnDamage", damage);
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            isEnterDamage = false;
        }
    }
}
