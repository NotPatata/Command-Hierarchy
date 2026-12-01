using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] Transform CameraTrans;
    [SerializeField] float MinRotation = -30;
    [SerializeField] float MaxRotation = 210;
    [SerializeField] float HorizontalInput;
    [SerializeField] float VerticalInput;
    [SerializeField] float Sensibility;
    public bool CursorLocked;
    public bool MovementEnabled;
    private void Awake()
    {
        CameraTrans = Camera.main.transform;
    }
    private void Update()
    {
        CursorState();
        if (MovementEnabled)
        {
            PlayerInput();
            MoveCamera();
        }
    }
    private void CursorState()
    {
        if (CursorLocked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
    private void PlayerInput()
    {
        if (CursorLocked)
        {
            HorizontalInput += Input.GetAxis("Mouse X") * Sensibility;
            VerticalInput += Input.GetAxis("Mouse Y") * Sensibility;
        }
    }
    private void MoveCamera()
    {
        HorizontalInput = Mathf.Clamp(HorizontalInput, MinRotation, MaxRotation);
        VerticalInput = Mathf.Clamp(VerticalInput, -90f, 90f);

        transform.rotation = Quaternion.Euler(0, HorizontalInput, 0);
        CameraTrans.localRotation = Quaternion.Euler(-VerticalInput, 0, 0);
        
    }
}
