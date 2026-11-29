using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamPos : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float distance = 4.0f;
    [SerializeField] private float rightOffset = 0.6f;
    [SerializeField] private float mouseSensitivity = 3.0f;
    [SerializeField] private float minVerticalAngle = -35f;
    [SerializeField] private float maxVerticalAngle = 65f;
    [SerializeField] private float sphereRadius = 0.25f;
    [SerializeField] private float step = 5.0f;
    [SerializeField] private LayerMask collisionLayers;
    [SerializeField] private CharacterMover characterMover;
    [SerializeField] private Transform cameraFollow;

    private float yaw;
    private float pitch;
    private float currentDistance;
    Vector2 mouseAxis;

    private void Start()
    {
        currentDistance = distance;
    }

    private void Update()
    {
        if (player == null) return;

        mouseAxis = characterMover.input.Player.Look.ReadValue<Vector2>();

        yaw += mouseAxis.x * mouseSensitivity;
        pitch -= mouseAxis.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minVerticalAngle, maxVerticalAngle);

        Quaternion camRotation = Quaternion.Euler(pitch, yaw, 0f);

        Vector3 idealPosition = cameraFollow.position + camRotation * new Vector3(rightOffset, 0f, -distance);

        Vector3 direction = idealPosition - cameraFollow.position;
        float maxDistance = direction.magnitude;
        Vector3 directionNormalized = direction.normalized;

        if (Physics.SphereCast(cameraFollow.position, sphereRadius, directionNormalized, out RaycastHit hit, maxDistance, collisionLayers))
        {
            currentDistance = hit.distance;
        }
        else
        {
            currentDistance = Mathf.Lerp(currentDistance, maxDistance, Time.deltaTime * step);
        }

        transform.position = cameraFollow.position + directionNormalized * currentDistance;
        transform.rotation = camRotation;
    }
}