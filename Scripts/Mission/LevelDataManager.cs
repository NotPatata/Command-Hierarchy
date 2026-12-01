using TMPro;
using UnityEngine;

public class LevelDataManager : MonoBehaviour
{
    LevelManager levelManager;

    [SerializeField] TextMeshProUGUI Lv1Accuracy;
    [SerializeField] TextMeshProUGUI Lv2Accuracy;
    [SerializeField] TextMeshProUGUI Lv3Accuracy;

    private void Start()
    {
        levelManager = GetComponent<LevelManager>();
    }
    private void LateUpdate()
    {
        Lv1Accuracy.text = levelManager.Lv1Accuracy.ToString();
        Lv2Accuracy.text = levelManager.Lv2Accuracy.ToString();
        Lv3Accuracy.text = levelManager.Lv3Accuracy.ToString();
    }
}
