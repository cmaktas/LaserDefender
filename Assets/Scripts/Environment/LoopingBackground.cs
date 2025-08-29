using UnityEngine;

/// Loops multiple background tiles vertically to simulate infinite scrolling.
/// Sprite height is taken from a reference SpriteRenderer (Inspector assigned).
/// Scroll speed is fetched from GameSettings ScriptableObject.
public class LoopingBackground : MonoBehaviour
{
    [Header("Background Images")]
    [SerializeField] private Transform[] backgrounds;

    [Header("References")]
    [SerializeField] private SpriteRenderer referenceRenderer;

    [Header("Config")]
    [SerializeField] private GameSettings gameSettings;

    private float spriteHeight;

    private void Start()
    {
        if (backgrounds.Length == 0)
        {
            Debug.LogError("[LoopingBG] No backgrounds assigned!");
            enabled = false;
            return;
        }

        if (referenceRenderer == null)
        {
            Debug.LogError("[LoopingBG] Reference SpriteRenderer is not assigned!");
            enabled = false;
            return;
        }

        spriteHeight = referenceRenderer.bounds.size.y;
    }

    private void LateUpdate()
    {
        float scrollSpeed = gameSettings != null ? gameSettings.backgroundScrollSpeed : 1f;
        foreach (var bg in backgrounds)
        {
            bg.transform.position += scrollSpeed * Time.deltaTime * Vector3.down;
            if (bg.position.y <= -spriteHeight)
            {
                float highestY = GetHighestBackgroundY();
                bg.position = new Vector3(bg.position.x, highestY + spriteHeight - 0.01f, bg.position.z);
            }
        }
    }

    private float GetHighestBackgroundY()
    {
        float highest = float.MinValue;
        foreach (var bg in backgrounds)
        {
            if (bg.position.y > highest)
                highest = bg.position.y;
        }
        return highest;
    }
}
