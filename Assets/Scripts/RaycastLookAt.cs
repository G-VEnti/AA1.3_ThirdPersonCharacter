using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastLookAt : MonoBehaviour
{
    public float maxDistance = 1000;
    public LayerMask lookAtMask;
    public Vector3 lookingAt { get; private set; }

    void FixedUpdate()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, maxDistance, lookAtMask))
        {
            lookingAt = hit.point;
            Debug.DrawRay(transform.position, transform.forward * hit.distance, Color.red);
            Debug.DrawRay(hit.point, transform.forward * (maxDistance - hit.distance), Color.green);
        }
        else
        {
            lookingAt = transform.position + transform.forward * maxDistance;
            Debug.DrawRay(transform.position, transform.forward * maxDistance, Color.red);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.black;
        Gizmos.DrawWireSphere(lookingAt, 0.1f);
    }
}
