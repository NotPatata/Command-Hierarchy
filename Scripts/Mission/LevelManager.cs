using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [SerializeField] GameObject MissionReport;
    [SerializeField] int CurrentLvIx = 0;
    [SerializeField] GameObject Player;
    [SerializeField] List<GameObject> Levels;
    GameObject CurrentLevel;
    Transform CurrentCameraPos;
    MissionManager missionManager;
    public float Lv1Accuracy;
    public float Lv2Accuracy;
    public float Lv3Accuracy;
    private void Start()
    {
        missionManager = GetComponent<MissionManager>();
        CheckLevel();
    }

    [ContextMenu("PassLevel")]
    public void PassLevel()
    {
        CurrentLvIx++;
        if (CurrentLvIx >= Levels.Count)
        {
            MissionReport.SetActive(true);
            return;
        }

        CheckLevel();
    }
    private void CheckLevel()
    {
        CurrentLevel = Levels[CurrentLvIx];

        missionManager.ResetActiveMissions();
        missionManager.PickRandomActiveMission();

        DisableAllInteractables();
        EnableCurrentInteractables();

        MovePlayer();
    }
    private void EnableCurrentInteractables()
    {
        Transform Interactables = CurrentLevel.transform.Find("Interactables");
        Interactables.gameObject.SetActive(true);
    }
    private void DisableAllInteractables()
    {
        foreach (GameObject l in Levels)
        {
            Transform Interactables = l.transform.Find("Interactables");
            Interactables.gameObject.SetActive(false);
        }
    }
    private void MovePlayer()
    {
        CurrentCameraPos = CurrentLevel.transform.Find("CameraPos");
        Player.transform.position = CurrentCameraPos.position;
    }
    public void GameOver()
    {
        SceneManager.LoadScene(0);
    }
    
}
