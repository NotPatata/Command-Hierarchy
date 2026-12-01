using UnityEngine;

public class BeepSounder : MonoBehaviour
{
    bool Beeping = false;

    [SerializeField] float Frecuency;
    [SerializeField] private int SampleRate;
    [SerializeField] private float Increment;
    [SerializeField] private float Fase;


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            Beeping = true;
        }
        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            Beeping = false;
        }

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
    
}
