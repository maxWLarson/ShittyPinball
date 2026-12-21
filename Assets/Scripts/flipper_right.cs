using UnityEngine;
using UnityEngine.InputSystem;

public class flipper_right : MonoBehaviour
{
    public InputAction IA;

    private void OnEnable()
    {
        IA.Enable();
    }

    private void OnDisable()
    {
        IA.Disable();
    }

    void Update()
    {
        
    }
}
