using UnityEngine;

public class FollowMovement : MonoBehaviour
{
    private bool ImCloseToYou;
    public GameObject target;
    public float speed = 5f;
    public Vector3 offset;
    public float followRange = 10f;

    void Update()
    {
        if(target != null && Vector2.Distance(transform.position, target.transform.position) <= followRange)
        {
            ImCloseToYou = true;
        }
    }
    void FixedUpdate()
    {
        if (ImCloseToYou)
        {
            transform.position = Vector3.Lerp(transform.position, target.transform.position + offset, Time.fixedDeltaTime * speed);
        }
    }
}


/*

if (target != null && Vector2.Distance(transform.position, target.transform.position) <= followRange)
{
    ImCloseToYou = true;
}

*/