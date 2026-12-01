using System.Collections.Generic;
using UnityEngine;

public class MissionManager : MonoBehaviour
{
    LevelManager LvManager;
    public TextAsset CurrentMission;
    [SerializeField] List<TextAsset> MissionList;
    [SerializeField] List<TextAsset> ActiveMissions;
    public int CurrentMissionIx = 0;
    public int MissionAmmount;
    private void Awake()
    {
        LvManager = GetComponent<LevelManager>();
        ResetActiveMissions();
        PickRandomActiveMission();
    }
    private void Update()
    {
        if (CurrentMissionIx >= MissionAmmount + 1)
        {
            LvManager.PassLevel();
        }
    }
    [ContextMenu("PickRandomMission")]
    public TextAsset PickRandomActiveMission()
    {
        int MissionId = Random.Range(0, ActiveMissions.Count);

        CurrentMission = ActiveMissions[MissionId];

        ActiveMissions.RemoveAt(MissionId);  
        CurrentMissionIx++;

        return CurrentMission;
    }
    public void ResetActiveMissions()
    {
        ActiveMissions = new List<TextAsset>(MissionList);
        CurrentMissionIx = 0;
    }
}
