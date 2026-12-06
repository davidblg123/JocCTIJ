using UnityEngine;

// Player simplu de animatii pentru efecte (vultur, explozie, eruptia de crengi).
// Tragi cadrele taiate in lista "Frames" si gata, fara Animator Controller.
[RequireComponent(typeof(SpriteRenderer))]
public class SimpleSpriteAnimation : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float framesPerSecond = 12f;
    [SerializeField] private bool loop = true;
    // Pentru efecte care ruleaza o singura data (explozie, eruptie)
    [SerializeField] private bool destroyWhenFinished = false;

    private SpriteRenderer spriteRenderer;
    private int frameIndex;
    private float timer;

    public float Duration => frames.Length / framesPerSecond;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (frames != null && frames.Length > 0)
        {
            spriteRenderer.sprite = frames[0];
        }
    }

    private void Update()
    {
        if (frames == null || frames.Length == 0 || framesPerSecond <= 0f) return;

        timer += Time.deltaTime;
        float frameTime = 1f / framesPerSecond;

        while (timer >= frameTime)
        {
            timer -= frameTime;
            frameIndex++;

            if (frameIndex >= frames.Length)
            {
                if (loop)
                {
                    frameIndex = 0;
                }
                else
                {
                    if (destroyWhenFinished) Destroy(gameObject);
                    enabled = false;
                    return;
                }
            }

            spriteRenderer.sprite = frames[frameIndex];
        }
    }
}
