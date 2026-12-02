using UnityEditorInternal;
using UnityEngine;
using UnityEngine.Events;


[CreateAssetMenu(fileName = "New Item Data", menuName = "Scritable Objects/ItemData")]
public class ItemData : ScriptableObject
{
    public Sprite sprte;
    [TextArea] public string description;

    public UnityEvent itemBehavior;

}
