using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MissionCensorRequester : MonoBehaviour
{
    private MissionManager missionManager;
    private LevelManager levelManager;
    [SerializeField] DocumentHolder DocHolder;

    [SerializeField] List<int> WordsToCensorIn;
    [SerializeField] List<int> KeyWordsIn;
    public List<int> CensoredWordIn;

    [SerializeField] string CensoredText;
    [SerializeField] TextAsset MissionTxt;

    [SerializeField] int correctCensor;
    [SerializeField] int incorrectCensor;

    public float ScorePercentage;
    private float CorrectSum;

    string CutMission;



    private void Start()
    {
        missionManager = FindAnyObjectByType<MissionManager>();
        levelManager = FindAnyObjectByType<LevelManager>();
    }
    private void Update()
    {
        if (missionManager.CurrentMission != MissionTxt)
        {
            WordsToCensorIn.Clear();
            KeyWordsIn.Clear();
            CensoredWordIn.Clear(); 

            MissionTxt = missionManager.CurrentMission; 
            CutMission = MissionTxt.text.Split('+')[1];
            GetWordsToCensor();
            GetKeyWords();
        }
    }
    private void GetWordsToCensor()
    {
        string[] CensorWords = CutMission.Split("-");
        foreach (string word in CensorWords) 
        {
            word.Replace(" ",string.Empty);
            WordsToCensorIn.Add(int.Parse(word));
        }
    }
    private void GetKeyWords()
    {
        string KeyWordsUnsplit = MissionTxt.text.Split('+')[2];
        string[] KeyWords = KeyWordsUnsplit.Split("-");
        foreach (string word in KeyWords)
        {
            word.Replace(" ", string.Empty);
            KeyWordsIn.Add(int.Parse(word));
        }
    }
    [ContextMenu("CheckSensor")]
    public void CheckCensor()
    {
        correctCensor = 0;
        incorrectCensor = 0;

        Document CensorDoc = DocHolder.HoldedDoc;
        CensoredWordIn = CensorDoc.CensoredWordIn;

        foreach (int I in CensoredWordIn)
        {
            if (WordsToCensorIn.Contains(I))
            {
                correctCensor++;
            }
            else
            {
                incorrectCensor++;
                if (KeyWordsIn.Contains(I)) 
                {
                    incorrectCensor++;
                }
            }
        }

        float AmountToCensor = WordsToCensorIn.Count;
        float CorrectCensor = correctCensor - incorrectCensor;
        float CorrectPercentage = (CorrectCensor / AmountToCensor) * 100;
        CorrectSum += CorrectPercentage;
        float AveragePercentage = CorrectSum / missionManager.CurrentMissionIx;
        levelManager.Lv1Accuracy = AveragePercentage;
    }
}
