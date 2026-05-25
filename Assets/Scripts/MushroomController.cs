using UnityEngine;

public class MushroomCounter : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private GameObject _wall; // Сюда перетащи стену в инспекторе
    [SerializeField] private LayerMask _mushroomLayer; // Слой, на котором лежат грибы

    private int _remainingMushrooms;

    void Start()
    {
        CountMushroomsInZone();
    }

    void CountMushroomsInZone()
    {
        // Используем масштаб куба для определения зоны поиска
        Vector3 center = transform.position;
        Vector3 halfExtents = transform.localScale / 2f;

        // Ищем все коллайдеры в зоне куба
        Collider[] colliders = Physics.OverlapBox(center, halfExtents, transform.rotation, _mushroomLayer);

        foreach (var col in colliders)
        {
            if (col.TryGetComponent<Mushroom>(out _))
            {
                _remainingMushrooms++;
            }
        }

        Debug.Log($"Грибов в зоне найдено: {_remainingMushrooms}");

        // Если вдруг зона пуста — сразу убираем стену
        CheckWallStatus();
    }

    private void OnEnable()
    {
        // Подписываемся на событие подбора любого гриба
        Mushroom.OnMushroomPicked += HandleMushroomPicked;
    }

    private void OnDisable()
    {
        // Отписываемся при уничтожении куба, чтобы не было ошибок
        Mushroom.OnMushroomPicked -= HandleMushroomPicked;
    }

    private void HandleMushroomPicked()
    {
        _remainingMushrooms--;
        Debug.Log($"Осталось грибов: {_remainingMushrooms}");
        CheckWallStatus();
    }

    private void CheckWallStatus()
    {
        if (_remainingMushrooms <= 0)
        {
            if (_wall != null)
            {
                _wall.SetActive(false);
                Debug.Log("Путь свободен!");
            }
        }
    }

    // Рисует зону поиска в эдиторе, чтобы ты видел, попадают ли грибы в куб
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0, 1, 0, 0.3f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(Vector3.zero, Vector3.one);
    }
}