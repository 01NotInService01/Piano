using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class ConvertToButton : MonoBehaviour
{
    public UnityEvent unityEvents = new UnityEvent();

    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit) && hit.collider.gameObject == gameObject)
            {
                unityEvents.Invoke();
            }
        }
    }
}