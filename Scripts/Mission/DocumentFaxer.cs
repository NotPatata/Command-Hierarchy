using UnityEngine;

public class DocumentFaxer : MonoBehaviour
{
    MissionManager missionManager;
    [SerializeField] DocumentHolder holder;
    [SerializeField] Transform EndPos;
    private MissionCensorRequester CensorRequester;
    AudioSource m_audioSource;

    private void Start()
    {
        CensorRequester = GetComponent<MissionCensorRequester>();
        m_audioSource = GetComponent<AudioSource>();
        missionManager = FindAnyObjectByType<MissionManager>();
    }
    private void LateUpdate()
    {
        if (!holder.IsInteractable) 
        { 
            holder.HoldedDoc.IsInteractable = false;
            holder.IsInteractable = true;
            PositionDocument();
        }
    }
    private void PositionDocument()
    {
        m_audioSource.Play();
        InvokeRepeating("LowerDocumentRng", .2f, .3f);
    }
    private void LowerDocumentRng()
    {
        float Rng = Random.Range(0.05f, 0.15f);
        holder.HoldedDoc.transform.position += new Vector3(0, -Rng, 0);

        if (holder.HoldedDoc.transform.position.y < EndPos.position.y)
        {
            CancelInvoke();
            holder.HoldedDoc.transform.position = EndPos.position;
            CensorRequester.CheckCensor();
            missionManager.PickRandomActiveMission();
            GameObject UsedDoc = holder.HoldedDoc.gameObject;
            holder.DeattachDoc();
            m_audioSource.Stop();
            Destroy(UsedDoc);
        }
    }
}
