using UnityEngine;
[RequireComponent(typeof(FocusCamera))]
public class FocusCamera_InteractionEnabler : MonoBehaviour
{
    [SerializeField] InteractionEnablerLink Link;
    FocusCamera focus;
    bool Interactable = false;
    private void Start()
    {
        focus = GetComponent<FocusCamera>();
    }
    private void Update()
    {
        CheckInteract();
    }
    public void CheckInteract()
    {
        if (Interactable != !focus.IsInteractable)
        {
            Interactable = !focus.IsInteractable;

            Link.IsEnabled = Interactable;
        }
    }
}
