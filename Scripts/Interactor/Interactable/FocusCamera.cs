using UnityEngine;
using UnityEngine.InputSystem;

public class FocusCamera : MonoBehaviour, Iinteractable
{
    public bool IsInteractable;
    [SerializeField] Transform CameraPoint;
    Vector3 OriginalCameraPosition;
    Quaternion OriginalCameraRotation;
    private CameraMovement cameraMover;
    [Header("Inputs")]
    [SerializeField] InputActionReference DesinteractInput;
    [SerializeField] float DesinteractFloat;

    private void Start()
    {
        CameraPoint = transform.Find("CameraPoint");
        cameraMover = FindAnyObjectByType<CameraMovement>().GetComponent<CameraMovement>();
    }
    public bool EnableInteract()
    {
        return IsInteractable;
    }
    private void Update()
    {
        if (!IsInteractable)
        {
            DesinteractFloat = DesinteractInput.action.ReadValue<float>();
            if (DesinteractFloat == 1)
            {
                Unfocus();
            }
        }
    }
    private void SetInteraction(bool Set)
    {
        IsInteractable = Set;
        Collider collider = GetComponent<Collider>();
        collider.enabled = Set;
    }
    public void Interact(Interactor I)
    {
        SaveOriginalPosition_Rotation();
        SetPositon_Rotation();
        SetInteraction(false);
        cameraMover.MovementEnabled = false;
        cameraMover.CursorLocked = false;
    }
    private void Unfocus()
    {
        ReturnOriginalPosition_Rotation();
        SetInteraction(true);
        cameraMover.MovementEnabled = true;
        cameraMover.CursorLocked = true;
    }
    private void SaveOriginalPosition_Rotation()
    {
        OriginalCameraPosition = Camera.main.transform.position;
        OriginalCameraRotation = Camera.main.transform.rotation;
    }
    private void ReturnOriginalPosition_Rotation()
    {
        Camera.main.transform.SetPositionAndRotation(OriginalCameraPosition, OriginalCameraRotation);
    }

    private void SetPositon_Rotation()
    {
        Camera.main.transform.SetPositionAndRotation(CameraPoint.position, CameraPoint.rotation);
    }
    
}
