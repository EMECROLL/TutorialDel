using UnityEngine;

public class CambiarColorcitos : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void OnCambiarRojo()
    {
        spriteRenderer.color = Color.red;
    }

    public void OnCambiarAmarillo()
    {
        spriteRenderer.color = Color.yellow;
    }

    public void OnCambiarCian()
    {
        spriteRenderer.color = Color.cyan;
    }

    public void OnCambiarVerde()
    {
        spriteRenderer.color = Color.green;
    }
}
