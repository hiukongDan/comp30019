using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageListener : MonoBehaviour
{
    private Controller controller;
    void Start()
    {
        controller = GetComponent<Controller>();
    }

    public void OnDamage(float damage)
    {
        if (!controller.isInvulnerable)
        {
            controller.UpdateHP(controller.HP - damage);
        }
    }
}
