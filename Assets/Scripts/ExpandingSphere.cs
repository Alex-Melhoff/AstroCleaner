using UnityEngine;
using System.Collections;

public class ExpandingSphere : MonoBehaviour
{
    public Vector3 targetScale = Vector3.one; // До какого размера расти
    public float expandTime = 0.5f;           // За какое время

    void Start()
    {
        // Начинаем с нулевого размера
        transform.localScale = Vector3.zero;
        StartCoroutine(Expand());
    }

    IEnumerator Expand()
    {
        float timer = 0f;
        while (timer < expandTime)
        {
            timer += Time.deltaTime;
            float progress = timer / expandTime;
            transform.localScale = Vector3.Lerp(Vector3.zero, targetScale, progress);
            yield return null;
        }

        // Фиксируем финальный размер
        transform.localScale = targetScale;

        // Ждем полсекунды, чтобы игрок увидел сферу, и уничтожаем
        yield return new WaitForSeconds(0.5f);
        Destroy(gameObject);
    }
}