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
    // Dupa ultimul cadru, sprite-ul ramane pe ultimul cadru si devine transparent treptat
    // in atatea secunde (0 = dispare instant). Merge doar cu Loop debifat.
    [SerializeField] private float fadeOutTime = 0f;

    private SpriteRenderer spriteRenderer;
    private int frameIndex;
    private float timer;
    private bool fading;
    private float fadeTimer;
    private float startAlpha;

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
        if (fading)
        {
            UpdateFade();
            return;
        }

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
                    if (fadeOutTime > 0f)
                    {
                        fading = true;
                        startAlpha = spriteRenderer.color.a;
                        return;
                    }
                    if (destroyWhenFinished) Destroy(gameObject);
                    enabled = false;
                    return;
                }
            }

            spriteRenderer.sprite = frames[frameIndex];
        }
    }

    private void UpdateFade()
    {
        fadeTimer += Time.deltaTime;
        float t = Mathf.Clamp01(fadeTimer / fadeOutTime);

        Color color = spriteRenderer.color;
        color.a = Mathf.Lerp(startAlpha, 0f, t);
        spriteRenderer.color = color;

        if (t >= 1f)
        {
            if (destroyWhenFinished) Destroy(gameObject);
            enabled = false;
        }
    }
}
