using UnityEngine;

public class PlayerDocumentHolder : MonoBehaviour
{
    public Document HoldedDoc;
    [SerializeField] Transform HoldPosition;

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
        }
    }
    public void DettachDoc()
    {
        if (HoldedDoc != null)
        {
            HoldedDoc = null;
        }
    }
}
