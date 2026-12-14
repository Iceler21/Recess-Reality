using System.Collections.Generic;
using UnityEngine;

public class PlayerBreadcrumbTrail : MonoBehaviour
{
    public struct Breadcrumb
    {
        public Vector2 position;
        public bool isAirborne;
    }

    [SerializeField] private float dropInterval = 0.15f;
    [SerializeField] private float minDistanceBetweenPoints = 0.8f;
    [SerializeField] private int maxBreadcrumbs = 50;

    public Queue<Breadcrumb> pathQueue = new Queue<Breadcrumb>();
    private float timer;
    private Vector2 lastRecordedPos;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        lastRecordedPos = transform.position;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= dropInterval)
        {
            timer = 0f;
            if (Vector2.Distance(transform.position, lastRecordedPos) >= minDistanceBetweenPoints)
            {
                bool airborne = rb != null && Mathf.Abs(rb.linearVelocity.y) > 0.5f;
                RecordPoint(airborne);
            }
        }
    }

    private void RecordPoint(bool airborne)
    {
        if (pathQueue.Count >= maxBreadcrumbs)
        {
            pathQueue.Dequeue();
        }

        lastRecordedPos = transform.position;
        pathQueue.Enqueue(new Breadcrumb
        {
            position = lastRecordedPos,
            isAirborne = airborne
        });
    }
}
