
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;

    private CharacterController controller;
    private Transform mainCamera;
    private Transform diverModel;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        mainCamera = Camera.main.transform;
        diverModel = transform.GetChild(0);

    }

    void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsGameStarted)
            return;

        // Keyboard input
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // Camera directions
        Vector3 forward = mainCamera.forward;
        Vector3 right = mainCamera.right;

        // Horizontal directions
        Vector3 horizontalForward = forward;
        horizontalForward.y = 0f;
        horizontalForward.Normalize();

        Vector3 horizontalRight = right;
        horizontalRight.y = 0f;
        horizontalRight.Normalize();

        // Calculate movement
        Vector3 move;

        if (z > 0f)
        {
            // W follows the exact camera direction
            move = forward * z + horizontalRight * x;
        }
        else
        {
            // S moves backwards horizontally
            move = horizontalRight * x + horizontalForward * z;
        }

        // Limit diagonal speed
        move = Vector3.ClampMagnitude(move, 1f);

        // Apply movement
        controller.Move(move * moveSpeed * Time.deltaTime);

       // Rotate diver towards movement direction
if (move.sqrMagnitude > 0.001f)
{
    Vector3 rotationDirection = move;

    if (z < 0f)
    {
        rotationDirection = -move;

        if (x != 0f)
        {
            rotationDirection = -horizontalForward * z + horizontalRight * x;
        }
    }

    Quaternion targetRotation = Quaternion.LookRotation(rotationDirection);

    diverModel.rotation = Quaternion.Slerp(
        diverModel.rotation,
        targetRotation,
        rotationSpeed * Time.deltaTime
    );
}


// Inventory input
for (int i = 0; i < 5; i++)
{
    KeyCode key = (KeyCode)((int)KeyCode.Alpha1 + i);

    if (Input.GetKeyDown(key))
    {
        GameManager.Instance.UseEffect(i);
    }
}
// Silence input
if (Input.GetKeyDown(KeyCode.R))
{
    GameManager.Instance.UseSilence();
}

        }
    }



