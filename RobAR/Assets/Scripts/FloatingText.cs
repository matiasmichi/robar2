using UnityEngine;
using TMPro;

public class FloatingText : MonoBehaviour
{
    public TMP_Text textMesh; // assign the TextMeshPro component in the prefab
    public float floatSpeed = 1f;
    public float fadeDuration = 1f;

    private Color startColor;
    private float lifetime;

    private void Awake()
    {
        if (textMesh == null)
            textMesh = GetComponentInChildren<TMP_Text>();

        startColor = textMesh.color;
    }

    public void SetText(string text, Color color)
    {
        textMesh.text = text;
        textMesh.color = color;
        startColor = color;
        lifetime = 0f;
    }

    private void Update()
    {
        lifetime += Time.deltaTime;

        // Float upward
        transform.position += Vector3.up * floatSpeed * Time.deltaTime;

        // Fade out
        float alpha = Mathf.Lerp(1f, 0f, lifetime / fadeDuration);
        textMesh.color = new Color(startColor.r, startColor.g, startColor.b, alpha);

        if (lifetime >= fadeDuration)
            Destroy(gameObject);
    }
}
