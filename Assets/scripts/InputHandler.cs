using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    [SerializeField] private Camera sceneCamera;
    [SerializeField] private LayerMask placementMask;
    private Vector2 mouseScreenPosition;

    [Header("Torretas")]
    [SerializeField] private InputActionReference TorreA_Action;
    [SerializeField] private InputActionReference TorreB_Action;
    [SerializeField] private InputActionReference TorreC_Action;

    public event Action<int> OnTurretSelected;

    private void OnEnable()
    {
        TorreA_Action.action.performed += ctx => OnTurretSelected?.Invoke(0);
        TorreB_Action.action.performed += ctx => OnTurretSelected?.Invoke(1);
        TorreC_Action.action.performed += ctx => OnTurretSelected?.Invoke(2);


        TorreA_Action.action.Enable();
        TorreB_Action.action.Enable();
        TorreC_Action.action.Enable();
    }

    private void OnDisable()
    {
        TorreA_Action.action.performed -= ctx => OnTurretSelected?.Invoke(0);
        TorreB_Action.action.performed -= ctx => OnTurretSelected?.Invoke(1);
        TorreC_Action.action.performed -= ctx => OnTurretSelected?.Invoke(2);

        TorreA_Action.action.Disable();
        TorreB_Action.action.Disable();
        TorreC_Action.action.Disable();
    }

    public Vector2 GetSelectedMapPosition()
    {
        mouseScreenPosition = Mouse.current.position.ReadValue();

        Vector3 mouseWorldPos = sceneCamera.ScreenToWorldPoint(new Vector3(mouseScreenPosition.x, mouseScreenPosition.y, sceneCamera.nearClipPlane));
        return mouseWorldPos;
    }
}