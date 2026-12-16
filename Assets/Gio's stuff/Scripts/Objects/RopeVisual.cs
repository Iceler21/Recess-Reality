using UnityEngine;

public class RopeVisual : MonoBehaviour
{
    public Transform anchorPoint;
    public Transform platformAttachPoint;
    private LineRenderer line;

    void Start()
    {
        line = GetComponent<LineRenderer>();
    }

    void Update()
    {
        if (anchorPoint != null && platformAttachPoint != null)
        {
            line.SetPosition(0, anchorPoint.position);
            line.SetPosition(1, platformAttachPoint.position);
        }
    }
}
