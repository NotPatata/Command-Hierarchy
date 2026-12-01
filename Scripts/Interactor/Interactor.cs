using UnityEngine;
using UnityEngine.InputSystem;
using BasicUtils;

interface Iinteractable
{
    public bool EnableInteract();
    public void Interact(Interactor I);
}

public class Interactor : MonoBehaviour
{
    [SerializeField] bool RayInterac;
    [SerializeField] bool ProxInterac;

    [SerializeField] GameObject ClosestObject;
    [SerializeField] float ClosestObjectDist;

    [SerializeField] float InteractionRange;

    private bool Interacted;
    [Header("Inputs")]
    [SerializeField] InputActionReference InteractInput;
    [SerializeField] float InteractionFloat;


    private void Update()
    {
        InteractionFloat = InteractInput.action.ReadValue<float>();
        if (InteractionFloat == 1 && !Interacted)
        {
            if (RayInterac) { RayInteraction(); }
            if (ProxInterac) { ProximityInteraction(); }
            Interacted = true;
        }
        if (InteractionFloat == 0) { Interacted = false; }
    }

    void ProximityInteraction()
    {
        GetClosestObject();
        if (ClosestObject != null) 
        {
            ClosestObject.GetComponent<Iinteractable>().Interact(this);
        }
    }

    void RayInteraction()
    {
        //Checks for raycast collition
        GameObject Target = UtilsClass.GetMouseHitGameObject(Camera.main, InteractionRange);
        if (Target == null) 
        { return; }
        //Checks for Iinteractable on the target
        if (Target.GetComponent<Iinteractable>() == null)
        { return; }
        //Checks if Iinteractable is available for interaction
        if (Target.GetComponent<Iinteractable>().EnableInteract() != true)
        { return; }

        Target.GetComponent<Iinteractable>().Interact(this);
    }

    void GetClosestObject()
    {
        ClosestObject = null;
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, InteractionRange);
        ClosestObjectDist = 20;
        foreach (Collider l in hitColliders)
        {
            if (l.GetComponent<Iinteractable>() != null && l.GetComponent<Iinteractable>().EnableInteract() == true) 
            {
                float thisDistance = Vector3.Distance(transform.position, l.transform.position);
                if (thisDistance < ClosestObjectDist)
                {
                    ClosestObject = l.gameObject;
                    ClosestObjectDist = thisDistance;
                }
            }
        }
    }

}
