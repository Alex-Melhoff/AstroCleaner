using UnityEngine;
using System.Collections;

public class TrashObject : MonoBehaviour
{
    [Header("Настройки уничтожения")]
    public float destroyTime = 0.3f;

    [Header("Спавн сферы")]
    public GameObject expandingSpherePrefab; // Сюда перетащим префаб желтой сферы
    public float expandTime = 0.5f;          // Время расширения сферы

    public void TakeDamage()
    {
        if (TryGetComponent<Collider>(out Collider col))
        {
            col.enabled = false;
        }

        StartCoroutine(DestroyAndSpawnSequence());
    }

    IEnumerator DestroyAndSpawnSequence()
    {
        float timer = 0f;
        Vector3 startScale = transform.localScale;

        // 1. Мусор уменьшается
        while (timer < destroyTime)
        {
            timer += Time.deltaTime;
            float progress = timer / destroyTime;
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, progress);
            yield return null;
        }

        // 2. Спавним желтую сферу на месте мусора
        if (expandingSpherePrefab != null)
        {
            Vector3 spawnPos = transform.position;
            GameObject newSphere = Instantiate(expandingSpherePrefab, spawnPos, Quaternion.identity);

            // Передаем сфере скрипт расширения, чтобы она знала, до какого размера расти
            ExpandingSphere sphereScript = newSphere.GetComponent<ExpandingSphere>();
            if (sphereScript != null)
            {
                sphereScript.targetScale = startScale; // Растем до размера исходного куба
                sphereScript.expandTime = expandTime;
            }
        }

        // 3. Удаляем сам мусор
        Destroy(gameObject);
    }
}