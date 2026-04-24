using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyContactDamage : MonoBehaviour
{
    public float damage;
    public float cooldown;
    private float lastHitTime;

    

    public void Init(float dataDamage, float dataCooldown)
    {
        damage = dataDamage;
        cooldown = dataCooldown;
    }

    private void OnTriggerStay2D(Collider2D other) {
        if (!other.CompareTag("Player")) return;

        if (Time.time - lastHitTime < cooldown) return;

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth == null) return;

        lastHitTime = Time.time;
        playerHealth.TakeDamage(damage);

    }
}
