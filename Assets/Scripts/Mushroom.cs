using UnityEngine;
using System; // Нужно для Action

public class Mushroom : MonoBehaviour, IInteractable
{
    // Статическое событие: куб подпишется один раз на весь класс
    public static event Action OnMushroomPicked;

    public void Interact()
    {
        // Оповещаем куб, что этот гриб собран
        OnMushroomPicked?.Invoke();

        Destroy(gameObject);
    }
}
