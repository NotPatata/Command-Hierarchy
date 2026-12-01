using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundStartRandomizer : MonoBehaviour
{
    AudioSource m_AudioSource;
    [SerializeField] float minVal;
    [SerializeField] float maxVal;
    private void Start()
    {
        m_AudioSource = GetComponent<AudioSource>();
        m_AudioSource.playOnAwake = false;
        StartCoroutine(RandomizeStart());
    }

    IEnumerator RandomizeStart()
    {
        float rng = Random.Range(minVal, maxVal);

        yield return new WaitForSeconds(rng);

        m_AudioSource.Play();
    }
}
