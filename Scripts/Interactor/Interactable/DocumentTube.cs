using UnityEngine;

public class DocumentTube : MonoBehaviour, Iinteractable
{
    [SerializeField] Document document;
    public bool IsInteractable;

    public bool EnableInteract()
    {
        return IsInteractable;
    }

    public void Interact(Interactor I)
    {
        FindAnyObjectByType<MailBox>().DoorIsOpen = false;
        document.gameObject.SetActive(true);
        document.Interact(I);
        Destroy(gameObject); 
    }
}
