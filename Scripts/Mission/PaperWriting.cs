using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
public class PaperWriting : MonoBehaviour
{
    MissionManager missionManager;
    LevelManager levelManager;
    AudioSource audioSource;
    [SerializeField] MorsePlayer Radio;

    private InteractionEnablerLink EnablerLink;
    [SerializeField] bool IsActive;
    [SerializeField] TextMeshPro textHolder;
    public string currentText = "";

    [SerializeField] List<string> UnwrappedMessage = new();
    [SerializeField] List<string> KeyWords = new();

    private float CorrectKeyWords;
    private float KeyWordsCount;
    public float CorrectPercentage;
    [SerializeField] float CorrectSum;
    private void Start()
    {
        EnablerLink = GetComponent<InteractionEnablerLink>();
        audioSource = GetComponent<AudioSource>();
        missionManager = FindAnyObjectByType<MissionManager>();
        levelManager = FindAnyObjectByType<LevelManager>();
   }
    private void Update()
    {
        if (IsActive != EnablerLink.IsEnabled)
        {
            IsActive = EnablerLink;

            if (Keyboard.current != null)
            {
                if (IsActive)
                {
                    Keyboard.current.onTextInput += OnTextInput;
                }
                else
                {
                    Keyboard.current.onTextInput -= OnTextInput;
                }
            }
        }
        return;
    }
    private void OnTextInput(char character)
    {   

        if (character == '\b')
        {
            if (currentText.Length > 0)
            {
                currentText = currentText.Substring(0, currentText.Length - 1);
            }
        }
        else if (character == '\n' || character == '\r')
        {
            Debug.Log("Submitted: " + currentText);
            CheckCode();
            missionManager.PickRandomActiveMission();
            Radio.UpdateMorseCode();
            audioSource.Play();
            currentText = string.Empty;
        }
        else if (char.IsControl(character))
        {
            return;
        }
        else
        {
            currentText += char.ToUpper(character);
        }
        textHolder.text = currentText;
    }
    public List<int> GetKeyWordsIds()
    {
        List<int> KeyWordsIx = new();
        KeyWordsIx.Clear();

        string KeyWordsString = missionManager.CurrentMission.text.Split("+")[2];
        string[] KeyWords = KeyWordsString.Split("-");
        foreach (string word in KeyWords)
        {
            word.Replace(" ", string.Empty);
            KeyWordsIx.Add(int.Parse(word));
        }
        return KeyWordsIx;
    }

    public string GetKeyWords()
    {
        List<int> KeyWordsId = GetKeyWordsIds();
        List<string> KeyWords = new();

        string Mission;
        string CutMission;
        CutMission = missionManager.CurrentMission.text.Split("+")[0];
        Mission = CutMission.Split("*")[1];
        string[] UnwrappedMission = Mission.Split(" ");

        foreach (int id in KeyWordsId)
        {
            KeyWords.Add(UnwrappedMission[id]);
        }

        string KeyCode = string.Empty;

        foreach (string Word in KeyWords)
        {
            KeyCode = KeyCode + " " + Word;
        }
        KeyCode = KeyCode.Substring(1);
        return KeyCode;
    }
    private void CheckCode()
    {
        UnwrapKeyWords();
        KeyWordsCount = KeyWords.Count;
        CorrectKeyWords = 0;
        UnwrapMessage();

        foreach (string key in KeyWords)
        {
            if (UnwrappedMessage.Contains(key))
            {
                UnwrappedMessage.Remove(key);
                CorrectKeyWords++;
            }
        }
        Debug.Log("Message:" + CorrectKeyWords + " / " + KeyWordsCount);
        CorrectPercentage = (CorrectKeyWords / KeyWordsCount) * 100;
        CorrectSum += CorrectPercentage;
        float averagePercentage = CorrectSum / missionManager.CurrentMissionIx;
        levelManager.Lv3Accuracy = averagePercentage;
    }
    private void UnwrapMessage()
    {
        UnwrappedMessage.Clear();
        string[] MessageArray = currentText.Split(" ");
        foreach (string Message in MessageArray)
        {
            UnwrappedMessage.Add(Message);
        }
    }
    private void UnwrapKeyWords()
    {
        KeyWords.Clear();
        string[] MessageArray = GetKeyWords().Split(" ");
        foreach (string Message in MessageArray)
        {
            KeyWords.Add(Message);
        }
    }
}
