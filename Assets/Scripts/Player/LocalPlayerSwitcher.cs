using UnityEngine;
using UnityEngine.InputSystem;

// Только для локального тестирования до реализации мультиплеера.
[DefaultExecutionOrder(-100)]
public class LocalPlayerSwitcher : MonoBehaviour
{
    [SerializeField] private PlayerMovement _first;
    [SerializeField] private PlayerMovement _second;
    private bool _firstActive = true;

    private void Awake() => Apply();

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.tabKey.wasPressedThisFrame) return;
        _firstActive = !_firstActive;
        Apply();
    }

    private void Apply()
    {
        if (_first != null) _first.AcceptLocalInput = _firstActive;
        if (_second != null) _second.AcceptLocalInput = !_firstActive;
    }
}
