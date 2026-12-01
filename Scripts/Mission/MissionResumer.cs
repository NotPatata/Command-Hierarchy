using BasicUtils;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using TMProUtilities;
using UnityEngine;

public class MissionResumer : MonoBehaviour
{
    [SerializeField] TextMeshPro textHolder;

    [SerializeField] GameObject WordHighlight;
    [SerializeField] GameObject WordCensor;
    [SerializeField] Transform CensorBlocks;

    [SerializeField] string CutMissionTxt;
    [SerializeField] List<string> UnwrapedMission;
    [SerializeField] List<int> CensoredWordIn;
    [SerializeField] List<int> KeywordsIn;

    [SerializeField] Vector3 MousePos;
    [SerializeField] Vector3 HighlightedWordPos;
    [SerializeField] DocumentHolder DocHolder;
    private bool HasDocument;
    GameObject HighlightGhost;
    private void Update()
    {
        if (DocHolder.HoldedDoc == null) { HasDocument = false; textHolder.text = string.Empty; ClearCensorBlocks(); if (HighlightGhost) { Destroy(HighlightGhost); } return; }

        if (!HasDocument)
        {
            ReadDocument();
        }
        PlayerInput();
    }
    private void PlayerInput()
    {
        MousePos = UtilsClass.MouseToWorldPos(Camera.main);
        HighlightWord();
        if (Input.GetMouseButtonDown(0))
        {
            CensorClickedWord();
        }
    }
    private void CensorClickedWord()
    {
        int WordIndex = TMP_TextUtilities.FindIntersectingWord(textHolder, MousePos, null);
        if (WordIndex != -1)
        {
            CensorWord(WordIndex, textHolder);
            CensorWord(WordIndex, DocHolder.HoldedDoc.textHolder);

            if (!CensoredWordIn.Contains(WordIndex))
            {
                CensoredWordIn.Add(WordIndex);
                CensoredWordIn.Sort();
                DocHolder.HoldedDoc.CensoredWordIn = CensoredWordIn;
            }
        }
    }
    private void UnwrapText()
    {
        string[] wordArray = CutMissionTxt.Split(" ");
        foreach (string word in wordArray)
        {
            UnwrapedMission.Add(word);
        }
        textHolder.text = CutMissionTxt;
    }
    private void CleanText()
    {
        for (int i = UnwrapedMission.Count - 1; i >= 0; i--)
        {
            for (int c = CensoredWordIn.Count - 1; c >= 0; c--)
            {
                if (i == CensoredWordIn[c])
                {
                    UnwrapedMission.RemoveAt(i);
                }
            }
        }
    }
    private void ReadDocument()
    {
        CutMissionTxt = DocHolder.HoldedDoc.Text;
        UnwrapText();
        InstantiateHighlightGhost();
        textHolder.ForceMeshUpdate();
        CensorListedWords(textHolder, DocHolder.HoldedDoc.CensoredWordIn);
        HasDocument = true;
    }
    private void UpdateHighlightedWordPos()
    {
        int WordIndex = TMP_TextUtilities.FindIntersectingWord(textHolder, MousePos, null);

        HighlightedWordPos = Locate.GetWordWorldPosition(WordIndex, textHolder);
    }
    private void CensorWord(int WordIndex, TextMeshPro TextHolder)
    {
        GameObject CensorBlock = Instantiate(WordCensor);

        Vector3 WordPos = Locate.GetWordWorldPosition(WordIndex, TextHolder);
        Vector2 WordScale = Locate.GetWordScale(WordIndex, TextHolder);

        CensorBlock.transform.localScale = new Vector3(WordScale.x * TextHolder.transform.lossyScale.x, WordScale.y * TextHolder.transform.lossyScale.y, 0);
        CensorBlock.transform.SetPositionAndRotation(WordPos, TextHolder.transform.rotation);


        CensorBlock.transform.parent = TextHolder.transform.parent.Find("CensorBlocks") ? TextHolder.transform.parent.Find("CensorBlocks") : CensorBlocks;

        CensorBlock.transform.localScale += Vector3.forward * 0.02f;
    }
    private void ClearCensorBlocks()
    {
        foreach (Transform block in CensorBlocks)
        {
            Destroy(block.gameObject);
        }
    }
    private void HighlightWord()
    {
        int WordIndex = TMP_TextUtilities.FindIntersectingWord(textHolder, MousePos, null);
        if (WordIndex != -1)
        {
            UpdateHighlightedWordPos();
            Vector3 wordPos = HighlightedWordPos;
            HighlightGhost.transform.position = wordPos;

            Vector2 WordScale = Locate.GetWordScale(WordIndex, textHolder);

            HighlightGhost.transform.localScale = new(WordScale.x, WordScale.y, .02f);
        }
    }
    private void CensorListedWords(TextMeshPro TextHolder, List<int> IndexList)
    {
        foreach (int index in IndexList)
        {
            CensorWord(index, TextHolder);
        }
    }
    private void InstantiateHighlightGhost()
    {
        HighlightGhost = Instantiate(WordHighlight);
        HighlightGhost.transform.localScale = Vector3.zero;
        HighlightGhost.transform.rotation = textHolder.transform.rotation;
    }
}
