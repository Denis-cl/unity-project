using UnityEngine;

/// <summary>
/// «Живая» вода без шейдеров: фон плавно покачивается туда-сюда
/// (синусоида). Фон масштабирован чуть больше арены, поэтому
/// при смещении края не оголяются. Нагрузка — одно присвоение позиции.
/// </summary>
public class WaterSway : MonoBehaviour
{
    [SerializeField] private float speedX = 0.25f;      // скорость покачивания
    [SerializeField] private float speedY = 0.4f;
    [SerializeField] private float amplitude = 0.3f;    // ±0.3 ед. — заметно, но не тошнит

    private Vector3 basePos;

    private void Start()
    {
        basePos = transform.position;
    }

    private void Update()
    {
        float t = Time.time;
        transform.position = basePos + new Vector3(
            Mathf.Sin(t * speedX) * amplitude,
            Mathf.Sin(t * speedY) * amplitude * 0.6f,   // по Y слабее
            0f);
    }
}