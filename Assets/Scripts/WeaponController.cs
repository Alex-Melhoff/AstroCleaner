using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [Header("Ссылки")]
    public Transform firePoint;       // Кончик дула (пустой объект внутри Weapon)
    public LineRenderer laserLine;    // Компонент Line Renderer на этом же объекте

    [Header("Настройки стрельбы")]
    public float range = 50f;         // Максимальная дальность луча
    public float cooldown = 1f;       // Перезарядка в секундах
    public float laserDuration = 0.1f;// Сколько времени луч виден на экране

    private float nextFireTime = 0f;

    void Update()
    {
        // Проверяем нажатие ЛКМ и готовность к выстрелу
        if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + cooldown;
        }
    }

    void Shoot()
    {
        // 1. Включаем визуальный луч
        laserLine.enabled = true;

        // Начало луча всегда у дула оружия
        laserLine.SetPosition(0, firePoint.position);

        // 2. Пускаем невидимый луч из ЦЕНТРА ЭКРАНА (где наш UI-прицел)
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0f));
        RaycastHit hit;

        // 3. Проверяем попадание
        if (Physics.Raycast(ray, out hit, range, ~0, QueryTriggerInteraction.Ignore))
        {
            // Рисуем луч до точки попадания
            laserLine.SetPosition(1, hit.point);

            // Проверяем, что именно мы подстрелили
            if (hit.collider.TryGetComponent<TrashObject>(out TrashObject trash))
            {
                trash.TakeDamage();
            }
            else if (hit.collider.TryGetComponent<BossObject>(out BossObject boss))
            {
                boss.TakeDamage(); // 1 урон за выстрел
            }
        }
        else
        {
            // Если не попали — рисуем луч на максимальную дальность
            laserLine.SetPosition(1, ray.GetPoint(range));
        }

        // 4. Выключаем луч через заданное время
        Invoke(nameof(HideLaser), laserDuration);
    }

    void HideLaser()
    {
        laserLine.enabled = false;
    }
}