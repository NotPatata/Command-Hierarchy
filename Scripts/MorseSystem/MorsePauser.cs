using UnityEngine;

public class MorsePauser : MonoBehaviour, Iinteractable
{
    public bool IsInteractable;
    [SerializeField] MorsePlayer Player;

    public bool EnableInteract()
    {
        return IsInteractable;
    }
    public void Interact(Interactor I)
    {
        Player.MorseEnabled = !Player.MorseEnabled;
    }


}
