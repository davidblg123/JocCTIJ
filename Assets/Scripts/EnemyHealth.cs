using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Pune acest script pe orice inamic. Inamicul are nevoie de un Collider2D
// (ca sa poata fi lovit) si, optional, de un Rigidbody2D (pentru knockback).
public class EnemyHealth : MonoBehaviour
{
    // Lista cu toti inamicii vii din scena (folosita de vultur ca sa-si gaseasca tinta)
    public static readonly List<EnemyHealth> All = new List<EnemyHealth>();

    [SerializeField] private int maxHealth = 1000;
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField] private float flashDuration = 0.1f;
    // Cat timp dupa knockback inamicul e "ametit" (util cand o sa-i faci AI de miscare)
    [SerializeField] private float knockbackStunTime = 0.25f;

    private int currentHealth;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rigidBody;
    private Color originalColor;
    private float stunnedUntil;

    public bool IsDead { get; private set; }
    public bool IsStunned => Time.time < stunnedUntil;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rigidBody = GetComponent<Rigidbody2D>();
        if (spriteRenderer != null) originalColor = spriteRenderer.color;
        currentHealth = maxHealth;
    }

    private void OnEnable() => All.Add(this);
    private void OnDisable() => All.Remove(this);

    public void TakeDamage(int amount) => TakeDamage(amount, Vector2.zero);

    public void TakeDamage(int amount, Vector2 knockback)
    {
        if (IsDead) return;

        currentHealth -= amount;
        Debug.Log($"{name} a primit {amount} damage ({currentHealth}/{maxHealth} HP)");

        if (spriteRenderer != null)
        {
            StopAllCoroutines();
            StartCoroutine(Flash());
        }

        if (rigidBody != null && knockback != Vector2.zero)
        {
            rigidBody.linearVelocity = knockback;
            stunnedUntil = Time.time + knockbackStunTime;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private IEnumerator Flash()
    {
        spriteRenderer.color = flashColor;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = originalColor;
    }

    private void Die()
    {
        IsDead = true;
        Debug.Log($"{name} a murit");
        // Mai tarziu aici poti porni o animatie de moarte inainte de Destroy
        Destroy(gameObject);
    }

    // Cel mai apropiat inamic viu care e vizibil in camera, sau null daca nu exista
    public static EnemyHealth GetNearestVisible(Vector2 from, Camera cam)
    {
        EnemyHealth nearest = null;
        float bestDistance = float.MaxValue;

        foreach (EnemyHealth enemy in All)
        {
            if (enemy == null || enemy.IsDead) continue;

            Vector3 viewport = cam.WorldToViewportPoint(enemy.transform.position);
            bool onScreen = viewport.x >= 0f && viewport.x <= 1f && viewport.y >= 0f && viewport.y <= 1f;
            if (!onScreen) continue;

            float distance = Vector2.Distance(from, enemy.transform.position);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                nearest = enemy;
            }
        }

        return nearest;
    }
}
