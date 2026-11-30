using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
    public static List<ItemData> Items = new();

    private bool _isOpen;
    public GameObject inventory;
    public void OpenInventory()
    {
        _isOpen = true;
        inventory.SetActive(true);

        Time.timeScale = 0;
    }

    public void CloseInventory()
    {
        _isOpen = false;
        inventory.SetActive(false);

        Time.timeScale = 1;
    }

    public void ToggleInventory(InputAction.CallbackContext ctx)
    {
        if (ctx.canceled)
            return;

        _isOpen = !_isOpen;
        inventory.SetActive(_isOpen);

        Time.timeScale = _isOpen ? 0 : 1;
    }
}
