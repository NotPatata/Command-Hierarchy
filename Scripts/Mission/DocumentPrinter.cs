using System.Collections;
using System.Collections.Generic;
using TMPro;
using TMProUtilities;
using UnityEngine;

public class DocumentPrinter : MonoBehaviour
{
    private MissionManager missionManager;
    [SerializeField] GameObject documentPrefab;

    [SerializeField] Transform PrintSpawn;
    [SerializeField] Transform PrintEndPoint;

    [SerializeField] GameObject LastPrintedDocument;
    [SerializeField] GameObject WordCensor;

    [SerializeField] TextAsset MissionTxt;
    [SerializeField] LightPulser Pulser;
    [SerializeField] bool HasDocument;
    [SerializeField] private string Text;
    [Range(0,100)]
    public int SuccesRate;
    AudioSource m_audioSource;
    private void Start()
    {
        missionManager = FindAnyObjectByType<MissionManager>();
        m_audioSource = GetComponent<AudioSource>();
    }
    private void Update()
    {
        if (missionManager.CurrentMission != MissionTxt)
        {
            MissionTxt = missionManager.CurrentMission;
            HasDocument = true;
            Pulser.IsPulsing = HasDocument;
        }
    }
    private string ExtractMission()
    {
        string Mission;
        string CutMission;
        CutMission = MissionTxt.text.Split("+")[0]; 
        Mission = CutMission.Split("*")[1];

        return Mission;
    }
    [ContextMenu("PrintDocument")]
    public void PrintDocument()
    {
        if (HasDocument)
        {
            LastPrintedDocument = Instantiate(documentPrefab, PrintSpawn.position, PrintSpawn.rotation);
            Document LastDocData = LastPrintedDocument.GetComponent<Document>();
            LastDocData.RawMission = MissionTxt;

            Text = ExtractMission();
            LastDocData.textHolder.text = Text;
            
            HasDocument = false;
            Pulser.IsPulsing = HasDocument;

            m_audioSource.Play();
            StartCoroutine(Censor_Position());
        }
    }
    IEnumerator Censor_Position()
    {
        yield return new WaitForSeconds(1);

        CensorListedWords();
        PositionDocument();
        
    }
    private void PositionDocument()
    {
        InvokeRepeating("LiftDocumentRng", .2f, .3f);
    }
    private void LiftDocumentRng()
    {
        float Rng = Random.Range(0.05f, 0.15f);
        LastPrintedDocument.transform.position += new Vector3(0,Rng,0);
        
        if (LastPrintedDocument.transform.position.y > PrintEndPoint.position.y)
        {
            CancelInvoke();
            LastPrintedDocument.transform.position = PrintEndPoint.position;
            m_audioSource.Stop();
        }
    }
    private void CensorWord(int WordIndex, TextMeshPro TextHolder)
    {
        GameObject CensorBlock = Instantiate(WordCensor);

        Vector3 WordPos = Locate.GetWordWorldPosition(WordIndex, TextHolder);
        Vector2 WordScale = Locate.GetWordScale(WordIndex, TextHolder);

        CensorBlock.transform.localScale = new Vector3(WordScale.x * TextHolder.transform.lossyScale.x, WordScale.y * TextHolder.transform.lossyScale.y, 0);
        CensorBlock.transform.SetPositionAndRotation(WordPos, TextHolder.transform.rotation);


        CensorBlock.transform.parent = TextHolder.transform.parent.Find("CensorBlocks") ? TextHolder.transform.parent.Find("CensorBlocks") : null;

        CensorBlock.transform.localScale += Vector3.forward * 0.02f;
        LastPrintedDocument.GetComponent<Document>().CensoredWordIn.Add(WordIndex);
    }
    [ContextMenu("CensorList")]
    public void CensorListedWords()
    {
        List<int> WordsToCensor = LastPrintedDocument.GetComponent<Document>().GetWordsToCensorIn();
        TextMeshPro DocumentText = LastPrintedDocument.GetComponent<Document>().textHolder;

        CensorListedWords(DocumentText, WordsToCensor);
    }
    private void CensorListedWords(TextMeshPro TextHolder, List<int> IndexList)
    {
        foreach (int index in IndexList)
        {
            CensorWord(index, TextHolder);
        }
    }
}
