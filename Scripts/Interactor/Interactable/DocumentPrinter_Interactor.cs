using UnityEngine;

public class DocumentPrinter_Interactor : MonoBehaviour, Iinteractable
{
    public bool IsInteractable;
    [SerializeField] DocumentPrinter Printer;

    public bool EnableInteract()
    {
        return IsInteractable;
    }
    public void Interact(Interactor I)
    {
        Printer.PrintDocument();
    }
}
