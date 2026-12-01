using TMPro;
using UnityEngine;

public class MorseWriterCodeUpdater : MonoBehaviour
{
    [SerializeField] TextMeshPro textHolder;
    [SerializeField] MorseWriter MorseWriter;
    private void Awake()
    {
        textHolder = transform.Find("TextHolder").GetComponent<TextMeshPro>();
    }
    private void Update()
    {
        textHolder.text = MorseWriter.code;
    }
}
