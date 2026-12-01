using UnityEngine;

public class DocumentHolder : MonoBehaviour, Iinteractable
{
    public bool IsInteractable;

    public Document HoldedDoc;
    [SerializeField] Transform HoldPosition;
    private PlayerDocumentHolder PlayerHolder;

    private void Awake()
    {
        HoldPosition = transform.Find("DocumentPosition");
    }
    public void AttachDoc(Document Doc)
    {
        if (HoldedDoc == null)
        {
            HoldedDoc = Doc;
            Doc.gameObject.transform.parent = HoldPosition;
            Doc.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            SetInteraction(false);
            Doc.IsInteractable = true;
            Doc.GetComponent<Collider>().enabled = true;
            Doc.holder = this;  
        }
    }
    public void DeattachDoc()
    {
        if (HoldedDoc != null)
        {
            HoldedDoc = null;
            SetInteraction(true);
        }
    }
    public bool EnableInteract()
    {
        return IsInteractable;
    }
    private void SetInteraction(bool Set)
    {
        IsInteractable = Set;
        Collider collider = GetComponent<Collider>();
        collider.enabled = Set;
    }
    public void Interact(Interactor I)
    {
        if (HoldedDoc != null) { return; }

        PlayerHolder = FindAnyObjectByType<PlayerDocumentHolder>();
        if (PlayerHolder.HoldedDoc == null) { return; }

        AttachDoc(PlayerHolder.HoldedDoc);
        PlayerHolder.DettachDoc();
        
    }
}