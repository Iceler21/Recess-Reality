using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
    public static List<ItemData> Items = new();

    private bool _isOpen;
    public GameObject inventory;

    private InventorySlot[] slots;

    private void Awake()
    {
        slots = GetComponentsInChildren<InventorySlot>(true);

    }


    public void OpenInventory()
    {
        _isOpen = true;
        inventory.SetActive(true);

        Time.timeScale = 0;
        EvaluateInventory();
    }

    public void CloseInventory()
    {
        _isOpen = false;
        inventory.SetActive(false);

        Time.timeScale = 1;
    }

    public void ToggleInventory(InputAction.CallbackContext ctx)
    {

        _isOpen = !_isOpen;
        inventory.SetActive(_isOpen);

        Time.timeScale = _isOpen ? 0 : 1;

        if (_isOpen)
        {
            EvaluateInventory();
        }
    }

    public void EvaluateInventory()
    {

        for (int i = 0; i < slots.Length; ++i)
        {
            slots[i].SetItem(i <= Items.Count -1 ? Items[i] : null);
        }

    }
}
