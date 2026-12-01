using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MorseEncrypter))]
public class MorsePlayer : MonoBehaviour
{
    MissionManager missionManager;
    MorseEncrypter encrypter;

    [SerializeField] float Frecuency = 800f;
    [SerializeField] private int SampleRate = 44100;
    private float Increment;
    private float Fase;
    private bool Beeping;

    [SerializeField] string MorseCode;
    [SerializeField] private List<char> UnwrappedCode;
    [SerializeField] private List<float> MorseTimes;

    public bool MorseEnabled;
    bool PlayingCode;

    public float UnitTime;

    [SerializeField] float LineTime;
    [SerializeField] float SpaceTime;
    [SerializeField] float PointTime;
    [SerializeField] float SlashTime;
    private void Awake()
    {
        missionManager = FindAnyObjectByType<MissionManager>();
        encrypter = GetComponent<MorseEncrypter>();
        if (MorseEnabled)
        {
            UpdateMorseCode();
            PlayCode();
        }
    }
    private void Update()
    {
        if (MorseEnabled)
        {
            if (!PlayingCode) { UpdateMorseCode(); PlayCode(); }
        }
        else
        {
            StopAllCoroutines(); PlayingCode = false; Beeping = false;
        }
    } 
    private void PlayCode()
    {
        PlayingCode = true;
        StartCoroutine(CodeCoroutine());
    }
    private void UpdateTimes()
    {
        LineTime = UnitTime * 3;
        SpaceTime = LineTime + 0.01f;
        PointTime = LineTime / 3;
        SlashTime = PointTime * 7;
    }
    [ContextMenu("UpdateMorseCode")]
    public void UpdateMorseCode()
    {
        StopAllCoroutines();
        PlayingCode = false; Beeping = false;
        GetMissionCode();
        UpdateTimes();
        UnwrapCode();
        ArrangeCode();
        MorseEnabled = !MorseEnabled;
        MorseEnabled = !MorseEnabled;
        PlayCode();
    }
    private void UnwrapCode()
    {
        UnwrappedCode.Clear();
        foreach (char c in MorseCode)
        {
            UnwrappedCode.Add(c);
        }
    }
    private void ArrangeCode()
    {
        MorseTimes.Clear();
        foreach (char c in UnwrappedCode)
        {
            float CharTime = 0;
            switch (c)
            {
                case ' ': CharTime = SpaceTime; break;
                case '/': CharTime = SlashTime; break;
                case '.': CharTime = PointTime; break;
                case '_': CharTime = LineTime;  break;
            }
            MorseTimes.Add(CharTime);
        }
    }
    IEnumerator CodeCoroutine()
    {
        foreach (float time in MorseTimes)
        {
            if (time != SlashTime && time != SpaceTime)
            {
                Beeping = true;
                yield return new WaitForSeconds(time);
                Beeping = false;
                yield return new WaitForSeconds(time);
            }
            else
            {
                Beeping = false;
                yield return new WaitForSeconds(time);
            }
        }
        PlayingCode = false;
    }
    void OnAudioFilterRead(float[] data, int channels)
    {
        Increment = Frecuency * 2f * Mathf.PI / SampleRate;

        for (int i = 0; i < data.Length; i += channels)
        {
            Fase += Increment;
            if (Fase > 2 * Mathf.PI) Fase -= 2 * Mathf.PI;

            for (int c = 0; c < channels; c++)
            {
                data[i + c] = Beeping ? Mathf.Sin(Fase) : 0f;
            }
        }
    }
    private void GetMissionCode()
    {
        encrypter.Message = GetKeyWords();
        encrypter.EncryptCode();
        MorseCode = encrypter.EncryptedCode;
    }
    public List<int> GetKeyWordsIds()
    {
        List<int> KeyWordsIx = new();
        KeyWordsIx.Clear();

        string KeyWordsString = missionManager.CurrentMission.text.Split("+")[2];
        string[] KeyWords = KeyWordsString.Split("-");
        foreach (string word in KeyWords)
        {
            word.Replace(" ", string.Empty);
            KeyWordsIx.Add(int.Parse(word));
        }
        return KeyWordsIx;
    }

    public string GetKeyWords()
    {
        List<int> KeyWordsId = GetKeyWordsIds();
        List<string> KeyWords = new();

        string Mission;
        string CutMission;
        CutMission = missionManager.CurrentMission.text.Split("+")[0];
        Mission = CutMission.Split("*")[1];
        string[] UnwrappedMission = Mission.Split(" ");

        foreach (int id in KeyWordsId)
        {
            KeyWords.Add(UnwrappedMission[id]);
        }

        string KeyCode = string.Empty;

        foreach (string Word in KeyWords)
        {
            KeyCode = KeyCode + " " + Word;
        }
        KeyCode = KeyCode.Substring(1);
        return KeyCode;
    }
}
