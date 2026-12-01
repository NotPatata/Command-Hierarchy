using TMPro;
using UnityEngine;

public class MailBox : MonoBehaviour
{
    private MissionManager missionManager;
    AudioSource m_AudioSource;

    [SerializeField] Animator DoorAnimator;
    [SerializeField] GameObject DocumentTubePrefab;

    public bool DoorIsOpen;

    public TextAsset MissionTxt;
    private string Text;
    private void Start()
    {
        missionManager = FindAnyObjectByType<MissionManager>();
        m_AudioSource = GetComponent<AudioSource>();
    }
    private void Update()
    {
        if (missionManager.CurrentMission != MissionTxt)
        {
            MissionTxt = missionManager.CurrentMission;
            SpawnMail();
        }
    }
    private void LateUpdate()
    {
        DoorAnimator.SetBool("IsOpen", DoorIsOpen);
    }
    [ContextMenu("SpawnMail")]
    private void SpawnMail()
    {
        m_AudioSource.Play();
        GameObject LastDocument = Instantiate(DocumentTubePrefab, transform.position,transform.rotation);

        PrintDocument(LastDocument);

        DoorIsOpen = true;
    }
    private string ExtractMission()
    {
        string Mission;
        string CutMission;
        CutMission = MissionTxt.text.Split("+")[0];
        Mission = CutMission.Split("*")[1];

        return Mission;
    }
    public void PrintDocument(GameObject DocumentTube)
    {
        Text = ExtractMission();
        TextMeshPro DocumentText = DocumentTube.transform.Find("Document").transform.Find("TextHolder").GetComponent<TextMeshPro>();
        DocumentText.text = Text;
    }
}
