using UnityEngine;

// Vulturul chemat de pasarea de pe umar.
// Zboara in linie dreapta spre pozitia pe care o avea inamicul cand s-a terminat asteptarea
// (nu urmareste inamicul daca acesta se misca intre timp).
[RequireComponent(typeof(SpriteRenderer))]
public class EagleStrike : MonoBehaviour
{
    [SerializeField] private int damage = 5;
    [SerializeField] private float speed = 14f;
    [SerializeField] private float hitRadius = 0.5f;
    // Daca nu loveste nimic, dispare dupa atatea secunde
    [SerializeField] private float lifetime = 4f;
    // Sprite-ul se roteste pe directia de zbor.
    // Sprite Drawn Angle = in ce directie zboara vulturul in desen (0 = drept spre dreapta,
    // negativ = in jos). Vulturul tau e desenat spre dreapta-jos, cam -25 de grade.
    [SerializeField] private bool rotateToDirection = true;
    [SerializeField] private float spriteDrawnAngle = -25f;

    // Pana ajunge la pozitia tintei, vulturul trece prin platforme si sol.
    // Dupa ce trece de ea (a ratat), explodeaza cand atinge solul.
    [SerializeField] private bool ignoreGroundBeforeTarget = true;

    [Header("Impact")]
    // Prefab cu SpriteRenderer + SimpleSpriteAnimation (explozia; loop off, destroy when finished)
    [SerializeField] private GameObject impactEffectPrefab;

    [Header("Placeholder (cat timp nu ai sprite)")]
    [SerializeField] private Vector2 placeholderSize = new Vector2(0.8f, 0.8f);
    [SerializeField] private Color placeholderColor = new Color(0.9f, 0.75f, 0.2f);

    private Vector2 direction = Vector2.down;
    private int groundMask;
    private float distanceToTarget;
    private float distanceTravelled;

    // Apelat de PlayerCombat imediat dupa Instantiate
    public void Init(Vector2 targetPosition)
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        PlaceholderSprite.ApplyIfEmpty(spriteRenderer, placeholderSize, placeholderColor);

        Vector2 toTarget = targetPosition - (Vector2)transform.position;
        distanceToTarget = toTarget.magnitude;
        direction = toTarget.normalized;
        if (rotateToDirection)
        {
            // Cand zboara spre stanga, oglindim sprite-ul pe verticala ca sa nu fie cu capul in jos.
            // Oglindirea schimba si unghiul din desen (din -25 devine +25).
            bool flyingLeft = direction.x < 0f;
            spriteRenderer.flipY = flyingLeft;
            float drawnAngle = flyingLeft ? -spriteDrawnAngle : spriteDrawnAngle;

            float flightAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, flightAngle - drawnAngle);
        }
    }

    private void Explode()
    {
        if (impactEffectPrefab != null)
        {
            Instantiate(impactEffectPrefab, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }

    private void Start()
    {
        groundMask = LayerMask.GetMask("Ground");
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        float step = speed * Time.deltaTime;
        transform.position += (Vector3)(direction * step);
        distanceTravelled += step;

        // Loveste primul inamic atins
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, hitRadius);
        foreach (Collider2D hit in hits)
        {
            EnemyHealth enemy = hit.GetComponentInParent<EnemyHealth>();
            if (enemy == null || enemy.IsDead) continue;

            enemy.TakeDamage(damage);
            Explode();
            return;
        }

        // Daca a ratat (inamicul s-a mutat) si a dat de sol/perete, explodeaza acolo.
        // Platformele de pe drum spre tinta sunt ignorate.
        bool passedTarget = distanceTravelled >= distanceToTarget;
        bool canHitGround = !ignoreGroundBeforeTarget || passedTarget;
        if (canHitGround && Physics2D.OverlapCircle(transform.position, hitRadius, groundMask))
        {
            Explode();
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, hitRadius);
    }
}
