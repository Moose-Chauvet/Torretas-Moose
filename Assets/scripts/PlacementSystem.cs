using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlacementSystem : MonoBehaviour
{
    [SerializeField] private GameObject mouseIndicador, cellIndicador;
    [SerializeField] private GameObject[] torrePrefabs;
    private int towerIndex = 0;
    [SerializeField] private InputHandler inputHandler;
    [SerializeField] private InputAction clickAction;

    public InputActionAsset inputActions;
    [SerializeField] private Grid grid;

    private void OnClickPerformed(InputAction.CallbackContext context)
    {
        Debug.Log("Click");
        Instantiate(torrePrefabs[towerIndex], cellIndicador.transform.position, Quaternion.identity);
    }

    private void Awake()
    {
        clickAction = inputActions.FindActionMap("Player").FindAction("Click");
        clickAction.performed += OnClickPerformed;
    }
    private void OnEnable()
    {
        inputHandler.OnTurretSelected += ChangeSelectedTower;
        clickAction.Enable();
    }

    private void OnDisable()
    {
        inputHandler.OnTurretSelected -= ChangeSelectedTower;
        clickAction.Disable();
    }

    private void ChangeSelectedTower(int index)
    {
        towerIndex = index;
    }


    private void Update()
    {
        Vector2 mousePosition = inputHandler.GetSelectedMapPosition();
        Vector3Int gridPos = grid.WorldToCell(new Vector3(mousePosition.x, mousePosition.y, 0));

        mouseIndicador.transform.position = mousePosition;
        cellIndicador.transform.position = grid.GetCellCenterWorld(gridPos);
    }


}