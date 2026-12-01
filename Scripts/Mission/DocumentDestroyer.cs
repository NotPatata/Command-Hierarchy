using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(DocumentHolder))]

public class DocumentDestroyer : MonoBehaviour
{
    private AudioSource audioSource;
    private MissionManager missionManager;
    private DocumentHolder holder;
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        holder = GetComponent<DocumentHolder>(); 
        missionManager = FindAnyObjectByType<MissionManager>();
    }
    private void LateUpdate()
    {
        if (!holder.IsInteractable) { DestroyDoc(); }

    }
    private void DestroyDoc()
    {
        GameObject Doc = holder.HoldedDoc.gameObject;
        holder.DeattachDoc();
        Destroy(Doc);
        missionManager.PickRandomActiveMission();
        audioSource.Play();
    }
}
