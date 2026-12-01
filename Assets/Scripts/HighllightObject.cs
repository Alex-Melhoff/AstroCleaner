using UnityEngine;

public class HighlightObject : MonoBehaviour
{
    [Header("Настройки свечения")]
    public Color highlightColor = Color.red;   // Цвет свечения
    public float emissionIntensity = 2f;       // Интенсивность свечения
    public float triggerRadius = 5f;           // Радиус активации

    [Header("Ссылки")]
    public Renderer objectRenderer;            // Renderer самого куба

    private Material originalMaterial;
    private Material highlightMaterial;
    private bool isHighlighted = false;

    void Start()
    {
        // Сохраняем оригинальный материал
        if (objectRenderer != null)
        {
            originalMaterial = objectRenderer.material;

            // Создаём копию материала для свечения (чтобы не менять оригинал)
            highlightMaterial = new Material(originalMaterial);
            highlightMaterial.EnableKeyword("_EMISSION");
            highlightMaterial.SetColor("_EmissionColor", highlightColor * emissionIntensity);
        }

        // Создаём триггер-сферу автоматически
        CreateTriggerSphere();
    }

    void CreateTriggerSphere()
    {
        // Создаём дочерний объект-сферу
        GameObject triggerObj = new GameObject("HighlightTrigger");
        triggerObj.transform.SetParent(transform);
        triggerObj.transform.localPosition = Vector3.zero;

        // Добавляем сферический коллайдер
        SphereCollider triggerCollider = triggerObj.AddComponent<SphereCollider>();
        triggerCollider.isTrigger = true;
        triggerCollider.radius = triggerRadius;

        // Добавляем скрипт-обработчик триггера
        HighlightTrigger trigger = triggerObj.AddComponent<HighlightTrigger>();
        trigger.parent = this; // Передаём ссылку на родителя
    }

    // Методы включения/выключения свечения (вызываются из HighlightTrigger)
    public void EnableHighlight()
    {
        if (objectRenderer != null && !isHighlighted)
        {
            objectRenderer.material = highlightMaterial;
            isHighlighted = true;
        }
    }

    public void DisableHighlight()
    {
        if (objectRenderer != null && isHighlighted)
        {
            objectRenderer.material = originalMaterial;
            isHighlighted = false;
        }
    }
}