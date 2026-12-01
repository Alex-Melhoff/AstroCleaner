using UnityEngine;
using System.Collections;

public class LootObject : MonoBehaviour
{
    [Header("Настройки сбора")]
    public float collectTime = 0.3f; // Время анимации сбора

    private bool isCollecting = false;

    // Срабатывает, когда игрок касается лута
    private void OnTriggerEnter(Collider other)
    {
        // Проверяем, что коснулся именно игрок (по тегу)
        if (other.CompareTag("Player") && !isCollecting)
        {
            isCollecting = true;
            StartCoroutine(CollectSequence());
        }
    }

    IEnumerator CollectSequence()
    {
        // Отключаем коллайдер, чтобы не сработало дважды
        if (TryGetComponent<Collider>(out Collider col))
        {
            col.enabled = false;
        }

        float timer = 0f;
        Vector3 startScale = transform.localScale;

        // Плавное уменьшение
        while (timer < collectTime)
        {
            timer += Time.deltaTime;
            float progress = timer / collectTime;
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, progress);
            yield return null;
        }

        Destroy(gameObject);
    }
}