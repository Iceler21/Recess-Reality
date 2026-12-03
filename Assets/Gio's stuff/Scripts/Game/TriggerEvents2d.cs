using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class TriggerEvents2d : MonoBehaviour
{

    public UnityEvent onEnter;
    public UnityEvent onStay;
    public UnityEvent OnExit;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter2D(Collider2D collision)
    {
        onEnter.Invoke();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        onStay.Invoke();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        OnExit.Invoke();
    }


}
