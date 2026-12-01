using UnityEngine;
using System.Collections;

public class BossObject : MonoBehaviour
{
    [Header("Характеристики")]
    public int maxHP = 5;
    public int currentHP;

    [Header("Стрельба босса")]
    public float fireInterval = 2f;      // Как часто стреляет (секунды)
    public float bossLaserDuration = 0.3f; // Как долго виден красный луч
    public Transform playerTarget;       // Ссылка на игрока
    public LineRenderer bossLaserLine;   // Компонент LineRenderer на боссе
    public Material bossLaserMaterial;   // Красный материал для луча
    public float detectionRadius = 30f; // Радиус, в котором босс видит игрока

    [Header("Визуал урона")]
    public float hitFlashDuration = 0.15f; // Сколько босс "вспыхивает" при попадании
    public Color hitColor = Color.white;   // Цвет вспышки
    public Renderer bossRenderer;          // Renderer куба босса

    private Color originalColor;
    private bool isDead = false;

    void Start()
    {
        currentHP = maxHP;

        // Сохраняем оригинальный цвет босса
        if (bossRenderer != null)
        {
            originalColor = bossRenderer.material.color;
        }

        // Настройка LineRenderer босса
        if (bossLaserLine != null)
        {
            bossLaserLine.positionCount = 2;
            bossLaserLine.startWidth = 0.1f;
            bossLaserLine.endWidth = 0.1f;
            bossLaserLine.material = bossLaserMaterial;
            bossLaserLine.enabled = false;
        }

        // Запускаем цикл стрельбы
        StartCoroutine(BossFireLoop());
    }

    IEnumerator BossFireLoop()
    {
        while (!isDead)
        {
            yield return new WaitForSeconds(fireInterval);

            // Проверяем, есть ли игрок и в радиусе ли он
            if (playerTarget != null && !isDead)
            {
                float distanceToPlayer = Vector3.Distance(transform.position, playerTarget.position);

                // Стреляем только если игрок в радиусе обнаружения
                if (distanceToPlayer <= detectionRadius)
                {
                    BossShoot();
                }
                else
                {
                    // Опционально: вывод в консоль для отладки
                    // Debug.Log($"Игрок слишком далеко: {distanceToPlayer:F1}м (радиус: {detectionRadius}м)");
                }
            }
        }
    }
    void BossShoot()
    {
        // Красный луч от босса к игроку
        bossLaserLine.enabled = true;
        bossLaserLine.SetPosition(0, transform.position);
        bossLaserLine.SetPosition(1, playerTarget.position);

        Debug.Log("Босс стреляет в игрока!");
        // Игрок не умирает — это чисто визуальный эффект для блокаута

        Invoke(nameof(HideBossLaser), bossLaserDuration);
    }

    void HideBossLaser()
    {
        if (bossLaserLine != null) bossLaserLine.enabled = false;
    }

    // Вызывается из WeaponController при попадании
    public void TakeDamage(int damage = 1)
    {
        if (isDead) return;

        currentHP -= damage;
        Debug.Log($"Босс получил урон. HP: {currentHP}/{maxHP}");

        // Эффект вспышки
        StartCoroutine(HitFlash());

        // Визуальное уменьшение размера пропорционально HP
        float scale = (float)currentHP / maxHP;
        transform.localScale = transform.localScale * (0.8f + 0.2f * scale);

        if (currentHP <= 0)
        {
            Die();
        }
    }

    IEnumerator HitFlash()
    {
        if (bossRenderer != null)
        {
            bossRenderer.material.color = hitColor;
            yield return new WaitForSeconds(hitFlashDuration);
            bossRenderer.material.color = originalColor;
        }
    }

    void Die()
    {
        isDead = true;
        Debug.Log("Босс уничтожен!");

        // Отключаем коллайдер и луч
        if (TryGetComponent<Collider>(out Collider col)) col.enabled = false;
        if (bossLaserLine != null) bossLaserLine.enabled = false;

        // Плавное исчезновение
        StartCoroutine(DeathSequence());
    }

    IEnumerator DeathSequence()
    {
        float timer = 0f;
        float duration = 0.5f;
        Vector3 startScale = transform.localScale;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float progress = timer / duration;
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, progress);
            yield return null;
        }

        Destroy(gameObject);
    }
}