using TMPro;
using UnityEngine;

public class MissionReader : MonoBehaviour
{
    private MissionManager missionManager;
    [SerializeField] TextMeshPro textHolder;
    [SerializeField] TextAsset MissionTxt;

    private void Start()
    {
        missionManager = FindAnyObjectByType<MissionManager>();
    }
    private void Update()
    {
        if (missionManager.CurrentMission != MissionTxt)
        {
            MissionTxt = missionManager.CurrentMission; 
            UpdateText();
        }
    }
    private void UpdateText()
    {
        if (textHolder != null && MissionTxt != null)
        {
            string CutText = MissionTxt.text.Split("+")[0];
            textHolder.text = CutText;
        }
    }
}