using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageZone : MonoBehaviour
{
    private float damageTimestamp;
    public float damageInterval = 1;
    public float damage;

    private bool isEnterDamage = false;
    private DamageListener.DamageEventData eventData;

    public void Start()
    {
        eventData = new DamageListener.DamageEventData();
        eventData.srcPosition = transform.position;
        eventData.damage = damage;
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            other.gameObject.SendMessage("OnDamage", eventData);
            damageTimestamp = Time.time;
            isEnterDamage = true;
        }
    }

    public void OnTriggerStay(Collider other)
    {
        if (other.tag == "Player" && isEnterDamage && damageTimestamp + damageInterval < Time.time)
        {
            damageTimestamp = Time.time;
            other.gameObject.SendMessage("OnDamage", eventData);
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
