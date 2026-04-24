using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHitKnockBack : MonoBehaviour
{
    [Header("Knockback")]
    [SerializeField] private float force = 3f;
    [SerializeField] private float maxForce = 5f;
    public Rigidbody2D rb;

    EnemyMovement movement;

    private void Start()
    {
        movement = GetComponent<EnemyMovement>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void Play(Vector2 hitDir)
    {
        if (movement == null) return;
        rb ??= GetComponent<Rigidbody2D>();

        Vector2 finalForce = hitDir.normalized * force;
        finalForce = Vector2.ClampMagnitude(finalForce, maxForce);

        //Debug.Log("Knock back " + finalForce);

        rb.AddForce(finalForce, ForceMode2D.Impulse);
    }
}
