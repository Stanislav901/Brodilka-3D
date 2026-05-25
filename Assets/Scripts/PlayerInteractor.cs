using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private float _rayDistance = 5;
    private Camera _camera;

    private void OnInteract()
    {
        Ray ray = new(_camera.transform.position, _camera.transform.forward);
        RaycastHit hit;


        if (Physics.Raycast(ray, out hit, _rayDistance))
        {
            print(hit.collider.name);

            if (hit.collider.TryGetComponent(out IInteractable interactable))
            {
                interactable.Interact();
            }
        }
    }
    private void Awake()
    {
        _camera = Camera.main;
    }
}
