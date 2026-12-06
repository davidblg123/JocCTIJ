using System.Collections;
using UnityEngine;

// Atacul de baza (combo de 2 jab-uri) si cele 2 abilitati (Root Slam si Vulturul).
// Se pune pe Player, langa PlayerMovement si PlayerJump.
public class PlayerCombat : MonoBehaviour
{
    [Header("Referinte")]
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerJump playerJump;

    [Header("Taste")]
    [SerializeField] private KeyCode basicAttackKey = KeyCode.Mouse0;
    [SerializeField] private KeyCode rootSlamKey = KeyCode.Q;
    [SerializeField] private KeyCode eagleKey = KeyCode.E;

    [Header("Atac de baza: 2 jab-uri")]
    [SerializeField] private int jab1Damage = 1;
    [SerializeField] private int jab2Damage = 1;
    // Cercul de lovire: offset.x e in fata player-ului, offset.y pe verticala
    [SerializeField] private Vector2 jabOffset = new Vector2(0.8f, 0f);
    [SerializeField] private float jabRadius = 0.6f;
    // Hit Delay = dupa cat timp de la apasare se da damage (potriveste-l cu cadrul de lovitura din animatie)
    [SerializeField] private float jab1HitDelay = 0.08f;
    [SerializeField] private float jab1Duration = 0.25f;
    [SerializeField] private float jab2HitDelay = 0.15f;
    [SerializeField] private float jab2Duration = 0.4f;
    [SerializeField] private Vector2 jab2Knockback = new Vector2(4f, 2f);
    // Cat timp dupa terminarea jab-ului 1 mai poti apasa ca sa faci jab-ul 2
    [SerializeField] private float comboWindow = 0.35f;
    [SerializeField] private float basicAttackCooldown = 0.4f;

    [Header("Abilitatea 1: Root Slam")]
    [SerializeField] private RootWave rootWavePrefab;
    [SerializeField] private float rootSlamCooldown = 4f;
    // Dupa cat timp de la apasare pumnul atinge pamantul si apare valul
    [SerializeField] private float rootSlamImpactDelay = 0.4f;
    // Cat dureaza toata animatia (cat timp player-ul nu se poate misca)
    [SerializeField] private float rootSlamDuration = 0.6f;
    // Unde apare valul fata de centrul player-ului (x = in fata, y = in jos spre picioare)
    [SerializeField] private Vector2 rootWaveSpawnOffset = new Vector2(0.8f, -0.5f);

    [Header("Abilitatea 2: Vulturul")]
    [SerializeField] private EagleStrike eaglePrefab;
    [SerializeField] private float eagleCooldown = 10f;
    [SerializeField] private float eagleMinDelay = 2f;
    [SerializeField] private float eagleMaxDelay = 3f;
    // Cat de sus deasupra marginii camerei apare vulturul
    [SerializeField] private float eagleSpawnMarginAbove = 1f;
    // Bula care apare cand tipa pasarea (prefab cu SimpleSpriteAnimation, optional)
    [SerializeField] private GameObject chirpBubblePrefab;
    // Pozitia bulei fata de centrul player-ului (x = in fata, y = in sus)
    [SerializeField] private Vector2 chirpBubbleOffset = new Vector2(0.5f, 1.3f);

    private bool isBusy;          // in timpul unui jab sau Root Slam
    private bool inJabCombo;
    private bool jab2Queued;
    private bool eagleCasting;    // in timpul celor 2-3 secunde de asteptare

    private float basicAttackTimer;
    private float rootSlamTimer;
    private float eagleTimer;

    // Pentru UI mai tarziu (ex. iconite de cooldown)
    public float RootSlamCooldownRemaining => Mathf.Max(0f, rootSlamTimer);
    public float EagleCooldownRemaining => Mathf.Max(0f, eagleTimer);

    private void Update()
    {
        basicAttackTimer -= Time.deltaTime;
        rootSlamTimer -= Time.deltaTime;
        eagleTimer -= Time.deltaTime;

        if (Input.GetKeyDown(basicAttackKey))
        {
            if (inJabCombo)
            {
                jab2Queued = true;
            }
            else if (!isBusy && basicAttackTimer <= 0f)
            {
                StartCoroutine(JabCombo());
            }
        }

        if (Input.GetKeyDown(rootSlamKey) && !isBusy && rootSlamTimer <= 0f && playerJump.IsGrounded)
        {
            StartCoroutine(RootSlam());
        }

        if (Input.GetKeyDown(eagleKey) && !isBusy && !eagleCasting && eagleTimer <= 0f)
        {
            if (EnemyHealth.GetNearestVisible(transform.position, Camera.main) == null)
            {
                Debug.Log("Nu exista niciun inamic pe ecran, vulturul nu poate fi chemat");
            }
            else
            {
                StartCoroutine(CallEagle());
            }
        }
    }

    // ---------------- Atac de baza ----------------

    private IEnumerator JabCombo()
    {
        isBusy = true;
        inJabCombo = true;
        jab2Queued = false;

        // Jab 1: scurt, fara knockback
        SetTriggerIfExists("Jab1");
        yield return new WaitForSeconds(jab1HitDelay);
        DealMeleeDamage(jab1Damage, Vector2.zero);

        // Asteptam sa se termine jab 1, plus fereastra de combo.
        // Daca jucatorul a apasat din nou, incepe jab 2 imediat ce s-a terminat jab 1.
        float jab1Remaining = jab1Duration - jab1HitDelay;
        float elapsed = 0f;
        while (elapsed < jab1Remaining + comboWindow)
        {
            if (jab2Queued && elapsed >= jab1Remaining) break;
            elapsed += Time.deltaTime;
            yield return null;
        }

        inJabCombo = false;

        if (jab2Queued)
        {
            // Jab 2: mai lung, cu knockback
            SetTriggerIfExists("Jab2");
            yield return new WaitForSeconds(jab2HitDelay);
            int dir = playerMovement.FacingDirection;
            DealMeleeDamage(jab2Damage, new Vector2(jab2Knockback.x * dir, jab2Knockback.y));
            yield return new WaitForSeconds(jab2Duration - jab2HitDelay);
        }

        isBusy = false;
        basicAttackTimer = basicAttackCooldown;
    }

    private void DealMeleeDamage(int damage, Vector2 knockback)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(GetJabCenter(), jabRadius);
        foreach (Collider2D hit in hits)
        {
            EnemyHealth enemy = hit.GetComponentInParent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage, knockback);
            }
        }
    }

    private Vector2 GetJabCenter()
    {
        int dir = playerMovement != null ? playerMovement.FacingDirection : 1;
        return (Vector2)transform.position + new Vector2(jabOffset.x * dir, jabOffset.y);
    }

    // ---------------- Abilitatea 1: Root Slam ----------------

    private IEnumerator RootSlam()
    {
        isBusy = true;
        rootSlamTimer = rootSlamCooldown;
        playerMovement.CanMove = false;
        playerJump.CanJump = false;

        SetTriggerIfExists("RootSlam");
        yield return new WaitForSeconds(rootSlamImpactDelay);

        if (rootWavePrefab != null)
        {
            int dir = playerMovement.FacingDirection;
            Vector2 spawnPos = (Vector2)transform.position + new Vector2(rootWaveSpawnOffset.x * dir, rootWaveSpawnOffset.y);
            RootWave wave = Instantiate(rootWavePrefab, spawnPos, Quaternion.identity);
            wave.Init(dir);
        }
        else
        {
            Debug.LogWarning("PlayerCombat: nu ai pus prefab-ul RootWave in Inspector");
        }

        yield return new WaitForSeconds(Mathf.Max(0f, rootSlamDuration - rootSlamImpactDelay));

        playerMovement.CanMove = true;
        playerJump.CanJump = true;
        isBusy = false;
    }

    // ---------------- Abilitatea 2: Vulturul ----------------

    private IEnumerator CallEagle()
    {
        eagleCasting = true;
        eagleTimer = eagleCooldown;

        // Pasarea de pe umar tipa dupa ajutor
        SetTriggerIfExists("CallEagle");
        if (chirpBubblePrefab != null)
        {
            Vector2 bubblePos = (Vector2)transform.position +
                new Vector2(chirpBubbleOffset.x * playerMovement.FacingDirection, chirpBubbleOffset.y);
            // Copil al player-ului, ca sa-l urmeze daca se misca
            Instantiate(chirpBubblePrefab, bubblePos, Quaternion.identity, transform);
        }
        yield return new WaitForSeconds(Random.Range(eagleMinDelay, eagleMaxDelay));

        eagleCasting = false;

        Camera cam = Camera.main;
        EnemyHealth target = EnemyHealth.GetNearestVisible(transform.position, cam);
        if (target == null)
        {
            // Inamicul a murit sau a iesit din ecran intre timp: anulam si dam cooldown-ul inapoi
            Debug.Log("Tinta vulturului a disparut, abilitatea a fost anulata");
            eagleTimer = 0f;
            yield break;
        }

        if (eaglePrefab == null)
        {
            Debug.LogWarning("PlayerCombat: nu ai pus prefab-ul Eagle in Inspector");
            yield break;
        }

        // X random pe latimea camerei, Y deasupra marginii de sus (in afara ecranului)
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;
        Vector3 camPos = cam.transform.position;
        Vector2 spawnPos = new Vector2(
            Random.Range(camPos.x - halfWidth, camPos.x + halfWidth),
            camPos.y + halfHeight + eagleSpawnMarginAbove);

        EagleStrike eagle = Instantiate(eaglePrefab, spawnPos, Quaternion.identity);
        // Pozitia inamicului din acest moment; vulturul nu-l mai urmareste dupa
        eagle.Init(target.transform.position);
    }

    // ---------------- Utilitare ----------------

    // Seteaza trigger-ul doar daca exista in Animator, ca sa nu primesti warning-uri
    // cat timp nu ai facut inca animatiile pentru atacuri.
    private void SetTriggerIfExists(string triggerName)
    {
        if (animator == null) return;
        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.type == AnimatorControllerParameterType.Trigger && parameter.name == triggerName)
            {
                animator.SetTrigger(triggerName);
                return;
            }
        }
    }

    private void OnDisable()
    {
        // Daca obiectul e dezactivat in timpul unei abilitati, nu lasam player-ul blocat
        if (playerMovement != null) playerMovement.CanMove = true;
        if (playerJump != null) playerJump.CanJump = true;
        isBusy = false;
        inJabCombo = false;
        eagleCasting = false;
    }

    // Cercul rosu din Scene view arata unde lovesc jab-urile
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(GetJabCenter(), jabRadius);
    }
}
