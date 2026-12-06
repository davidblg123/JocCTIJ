using UnityEngine;

// Daca un SpriteRenderer nu are sprite, ii pune un patrat colorat ca placeholder.
// Cand pui sprite-ul real in SpriteRenderer, placeholder-ul nu se mai aplica.
public static class PlaceholderSprite
{
    private static Sprite square;

    public static void ApplyIfEmpty(SpriteRenderer renderer, Vector2 size, Color color)
    {
        if (renderer == null || renderer.sprite != null) return;

        if (square == null)
        {
            Texture2D texture = Texture2D.whiteTexture; // 4x4 pixeli albi
            // 4 pixeli per unitate => patrat de 1x1 unitati
            square = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), texture.width);
        }

        renderer.sprite = square;
        renderer.color = color;
        renderer.transform.localScale = new Vector3(size.x, size.y, 1f);
    }
}
