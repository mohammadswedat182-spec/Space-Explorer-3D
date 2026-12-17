using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInventory))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 4f;
    public float gravity = -18f;
    public Transform cameraTransform;
    CharacterController controller;
    Vector2 mobileInput;
    float verticalVelocity;

    void Awake() { controller = GetComponent<CharacterController>(); }

    public void SetMoveInput(Vector2 input) => mobileInput = Vector2.ClampMagnitude(input, 1f);

    void Update()
    {
        Vector2 input = mobileInput;
#if UNITY_EDITOR || UNITY_STANDALONE
        if (input.sqrMagnitude < 0.01f)
            input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#endif
        Transform basis = cameraTransform != null ? cameraTransform : transform;
        Vector3 forward = basis.forward;
        Vector3 right = basis.right;
        forward.y = 0f; right.y = 0f;
        forward.Normalize(); right.Normalize();

        Vector3 move = forward * input.y + right * input.x;
        if (move.sqrMagnitude > 1f) move.Normalize();

        if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;
        Vector3 velocity = move * moveSpeed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        if (move.sqrMagnitude > 0.01f)
            transform.forward = Vector3.Slerp(transform.forward, move, 12f * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        ResourceNode node = other.GetComponent<ResourceNode>();
        if (node != null) node.Collect(GetComponent<PlayerInventory>());
    }
}
