using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class Document : MonoBehaviour, Iinteractable
{
    public bool IsInteractable;
    public TextAsset RawMission;
    public DocumentHolder holder;
    public TextMeshPro textHolder;
    public List<int> CensoredWordIn;
    public List<int> WordsToCensorIn;
    public List<int> KeyWordsIn;
    public string Text;

    string CutMission;

    private PlayerDocumentHolder PlayerHolder;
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
        PlayerHolder = FindAnyObjectByType<PlayerDocumentHolder>();
        PlayerHolder.AttachDoc(this);  
        SetInteraction(false);
        if (holder != null) { holder.DeattachDoc(); }

        Text = textHolder.text;
    }
    public List<int> GetWordsToCensorIn()
    {
        WordsToCensorIn.Clear();

        CutMission = RawMission.text.Split("+")[1];
        string[] CensorWords = CutMission.Split("-");
        foreach (string word in CensorWords)
        {
            word.Replace(" ", string.Empty);
            WordsToCensorIn.Add(int.Parse(word));
        }
        return WordsToCensorIn;
    }
    public List<int> GetKeyWordsIn()
    {
        KeyWordsIn.Clear();

        string KeyWordsString = RawMission.text.Split("+")[2];
        string[] KeyWords = KeyWordsString.Split("-");
        foreach (string word in KeyWords)
        {
            word.Replace(" ", string.Empty);
            KeyWordsIn.Add(int.Parse(word));
        }
        return KeyWordsIn;
    }
}
