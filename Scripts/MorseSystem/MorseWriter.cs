using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[RequireComponent(typeof(MorseEncrypter))]
[RequireComponent(typeof(MorseDecrypter))]
public class MorseWriter : MonoBehaviour
{
    MissionManager missionManager;
    LevelManager levelManager;
    MorseEncrypter encrypter;
    MorseDecrypter decrypter;

    [SerializeField] float lineTime;
    [SerializeField] float SimbolTimer;
    [SerializeField] float LeterSpaceTimer;
    [SerializeField] float WordSpaceTimer;
    [SerializeField] float SpaceTime;

    [SerializeField] bool Pressing;
    [SerializeField] bool Spacing;

    public string code;
    public string Message;
    [SerializeField] List<string> UnwrappedMessage = new();
    [SerializeField] List<string> KeyWords = new();

    private float CorrectKeyWords;
    private float KeyWordsCount;
    [SerializeField] float CorrectPercentage; 
    float correctSum;
    private void Start()
    {
        missionManager = FindAnyObjectByType<MissionManager>();
        levelManager = FindAnyObjectByType<LevelManager>();
        encrypter = GetComponent<MorseEncrypter>();
        decrypter = GetComponent<MorseDecrypter>();
    }
    void Update()
    {
        Timer();
        if (SimbolTimer > lineTime)
        {
            UpdateChar();
        }
        PlayerInput();

        decrypter.FullCode = code;
        decrypter.DecryptCode();
        Message = decrypter.DecryptedCode;

    }
    private void PlayerInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            Pressed();
        }
        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            Lifted();
        }
        if (Input.GetKeyDown(KeyCode.RightShift))
        {
            EraseLastDigit();
        }
        if (Input.GetKeyDown(KeyCode.Return))
        {
            CheckCode();  
            code = string.Empty;
        }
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
        
        correctSum += CorrectPercentage;
        float averagePercentage = correctSum / missionManager.CurrentMissionIx;
        levelManager.Lv2Accuracy = averagePercentage;
    }
    private void UpdateChar()
    {
        code = code[..^1];
        code += "_";
    }
    private void EraseLastDigit()
    {
        if (code.Length > 0)
        {
            code = code.Substring(0, code.Length - 1);

            Lifted();
        }
    }
    private void Pressed()
    {
        if (LeterSpaceTimer > lineTime)
        {
            LeterSpaceTimer = 0;
            WordSpaceTimer = 0;
            code += " ";
        }
        SimbolTimer = 0;
        LeterSpaceTimer = 0;
        WordSpaceTimer = 0;
        Pressing = true;
        Spacing = false;
        code += ".";
    }
    private void Lifted()
    {
        SimbolTimer = 0;
        LeterSpaceTimer = 0;
        WordSpaceTimer = 0;
        Pressing = false;
        Spacing = true;
    }
    private void Timer()
    {
        if (Pressing)
        {
            SimbolTimer += Time.deltaTime;
        }
        if (Spacing)
        {
            WordSpaceTimer += Time.deltaTime;
            LeterSpaceTimer += Time.deltaTime;
        }
        if (WordSpaceTimer > SpaceTime)
        {
            Spacing = false;
            WordSpaceTimer = 0;
            code += "/";
        }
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

    private void UnwrapMessage()
    {
        UnwrappedMessage.Clear();
        string[] MessageArray = Message.Split(" ");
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
