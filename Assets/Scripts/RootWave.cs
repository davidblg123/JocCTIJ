using System.Collections.Generic;
using UnityEngine;

// Valul de crengi creat de abilitatea Root Slam.
// Un hitbox invizibil merge pe sol in directia in care se uita player-ul, loveste fiecare
// inamic o singura data si lasa in urma lui erupții de crengi (segmentPrefab) la distante egale.
// Daca nu ai pus segmentPrefab, valul apare ca un patrat maro (placeholder).
[RequireComponent(typeof(SpriteRenderer))]
public class RootWave : MonoBehaviour
{
    [SerializeField] private int damage = 3;
    [SerializeField] private float speed = 8f;
    [SerializeField] private float maxDistance = 6f;
    // x = cat de tare e impins inamicul in directia valului, y = cat de tare in sus
    [SerializeField] private Vector2 knockback = new Vector2(5f, 3f);
    // Zona in care valul loveste (in unitati, centrata pe obiect)
    [SerializeField] private Vector2 hitboxSize = new Vector2(1f, 1f);

    [Header("Erupțiile de crengi")]
    // Prefab cu SpriteRenderer + SimpleSpriteAnimation (loop off, destroy when finished)
    [SerializeField] private GameObject segmentPrefab;
    // La cate unitati apare o erupție noua
    [SerializeField] private float segmentSpacing = 1f;
    // Bifeaza daca sprite-ul erupției e desenat spre dreapta
    [SerializeField] private bool segmentFacesRight = true;

    [Header("Placeholder (cat timp nu ai segmentPrefab)")]
    [SerializeField] private Vector2 placeholderSize = new Vector2(1f, 1f);
    [SerializeField] private Color placeholderColor = new Color(0.45f, 0.3f, 0.15f);

    private int direction = 1;
    private Vector2 startPosition;
    private float distanceAtLastSegment;
    private readonly HashSet<EnemyHealth> alreadyHit = new HashSet<EnemyHealth>();
    private int groundMask;

    // Apelat de PlayerCombat imediat dupa Instantiate
    public void Init(int facingDirection)
    {
        direction = facingDirection >= 0 ? 1 : -1;

        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (segmentPrefab != null)
        {
            // Hitbox-ul ramane invizibil, se vad doar erupțiile
            spriteRenderer.enabled = false;
        }
        else
        {
            PlaceholderSprite.ApplyIfEmpty(spriteRenderer, placeholderSize, placeholderColor);
        }
    }

    private void Start()
    {
        startPosition = transform.position;
        groundMask = LayerMask.GetMask("Ground");
        SpawnSegment(); // prima erupție, chiar langa pumn
    }

    private void Update()
    {
        transform.position += Vector3.right * (direction * speed * Time.deltaTime);

        HitEnemies();

        float travelled = Vector2.Distance(startPosition, transform.position);
        if (travelled - distanceAtLastSegment >= segmentSpacing)
        {
            distanceAtLastSegment = travelled;
            SpawnSegment();
        }

        // Se opreste daca a mers destul sau daca da de un perete (layer Ground)
        bool reachedMaxDistance = travelled >= maxDistance;
        bool hitWall = Physics2D.Raycast(transform.position, Vector2.right * direction, hitboxSize.x * 0.5f, groundMask);
        if (reachedMaxDistance || hitWall)
        {
            Destroy(gameObject);
        }
    }

    private void SpawnSegment()
    {
        if (segmentPrefab == null) return;

        // Erupția apare la nivelul solului (partea de jos a hitbox-ului).
        // Pune pivotul sprite-urilor pe "Bottom" ca sa stea pe sol.
        Vector2 groundPoint = (Vector2)transform.position + Vector2.down * (hitboxSize.y * 0.5f);
        GameObject segment = Instantiate(segmentPrefab, groundPoint, Quaternion.identity);

        SpriteRenderer segmentRenderer = segment.GetComponent<SpriteRenderer>();
        if (segmentRenderer != null)
        {
            segmentRenderer.flipX = segmentFacesRight ? direction < 0 : direction > 0;
        }
    }

    private void HitEnemies()
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(transform.position, hitboxSize, 0f);
        foreach (Collider2D hit in hits)
        {
            EnemyHealth enemy = hit.GetComponentInParent<EnemyHealth>();
            if (enemy == null || alreadyHit.Contains(enemy)) continue;

            alreadyHit.Add(enemy);
            enemy.TakeDamage(damage, new Vector2(knockback.x * direction, knockback.y));
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, hitboxSize);
    }
}
