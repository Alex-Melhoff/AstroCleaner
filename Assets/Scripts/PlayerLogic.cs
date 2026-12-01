using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerLogic : MonoBehaviour
{
    [Header("Movement Settings")]
    public float normalSpeed = 10f;
    public float boostSpeed = 20f;

    private Rigidbody rb;
    private Vector3 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero; // Или rb.velocity в старых версиях
    }
    void Update()
    {
        // 1. Считываем ввод
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        float y = 0;
        if (Input.GetKey(KeyCode.Space)) y += 1f;
        if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) y -= 1f;

        // 2. Вычисляем направление движения относительно камеры
        Camera cam = Camera.main;
        Vector3 moveDirection = Vector3.zero;

        if (cam != null)
        {
            // Получаем векторы "вперед" и "вправо" от камеры
            Vector3 camForward = cam.transform.forward;
            camForward.y = 0; // ОБНУЛЯЕМ Y! Иначе капсула будет наклоняться вверх/вниз
            camForward.Normalize();

            Vector3 camRight = cam.transform.right;
            camRight.y = 0; // Тоже обнуляем Y
            camRight.Normalize();

            // Складываем векторы на основе нажатых кнопок
            moveDirection = (camForward * v) + (camRight * h);
        }
        else
        {
            moveDirection = new Vector3(h, 0, v);
        }

        // Сохраняем вертикальное движение (Space/Ctrl)
        moveDirection.y = y;

        // Передаем вектор в FixedUpdate для физики
        this.moveInput = moveDirection;

        // ==========================================
        // 3. ПОВОРОТ КАПСУЛЫ В СТОРОНУ ДВИЖЕНИЯ
        // ==========================================

        // Создаем вектор только для поворота (игнорируем ось Y, чтобы не кувыркался)
        Vector3 directionToFace = new Vector3(moveDirection.x, 0, moveDirection.z);

        // Поворачиваем капсулу только если она куда-то движется по горизонтали
        if (directionToFace.sqrMagnitude > 0.1f)
        {
            // Вычисляем целевой поворот: капсула смотрит туда, куда движется
            Quaternion targetRotation = Quaternion.LookRotation(directionToFace);

            // Плавно поворачиваем капсулу (Slerp). 
            // 10f — это скорость поворота. Увеличьте до 15f или 20f, если хотите более резкий разворот.
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
        }
    }
    void FixedUpdate()
    {
        // Если нет ввода от клавиатуры
        if (moveInput.sqrMagnitude < 0.1f)
        {
            // "Мертвая зона": если скорость очень маленькая (дрейф), обнуляем её
            if (rb.linearVelocity.sqrMagnitude < 0.5f)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                return;
            }
        }

        // Если есть ввод — двигаемся
        float speed = Input.GetKey(KeyCode.LeftShift) ? boostSpeed : normalSpeed;
        rb.linearVelocity = moveInput.normalized * speed;
    }
}