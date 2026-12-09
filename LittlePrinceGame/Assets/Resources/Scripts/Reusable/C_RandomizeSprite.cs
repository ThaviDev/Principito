using UnityEngine;

public class C_RandomizeSprite : MonoBehaviour
{
    [SerializeField] Sprite[] m_sprites;
    [SerializeField] SpriteRenderer m_spriteRenderer;
    void Start()
    {
        if (m_spriteRenderer == null)
        {
            m_spriteRenderer = GetComponent<SpriteRenderer>();
        }
        if (m_sprites.Length > 0 && m_spriteRenderer != null)
        {
            int randomIndex = Random.Range(0, m_sprites.Length);
            m_spriteRenderer.sprite = m_sprites[randomIndex];
        }
    }
}
