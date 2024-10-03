using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageListener : MonoBehaviour
{
    public float damageForce = 1.0f;
    public class DamageEventData
    {
        public float damage;
        public Vector3 srcPosition;
    }

    private Controller controller;

    void Start()
    {
        controller = GetComponent<Controller>();
    }

    public void OnDamage(DamageEventData eventData)
    {
        if (!controller.isInvulnerable)
        {
            controller.UpdateHP(controller.HP - eventData.damage);
            GetComponent<CharacterController>().Move((transform.position - eventData.srcPosition).normalized * damageForce);
        }
    }
}
