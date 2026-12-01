using System.Collections.Generic;
using UnityEngine;

public class LightPulser : MonoBehaviour
{
    [SerializeField] List<Light> lights;
    [SerializeField] float Pulse_Length;
    public bool IsPulsing;
    private bool Pulse;
    private void Awake()
    {
        CheckPulsing();
    }
    private void LateUpdate()
    {
        if (IsPulsing != Pulse)
        {
            Pulse = IsPulsing;
            CheckPulsing();
        }
    }
    private void CheckPulsing()
    {
        if (IsPulsing)
        {
            CancelInvoke();
            InvokeRepeating(nameof(ToggleLights), Pulse_Length, Pulse_Length);
        }
        else
        {
            TurnOffLights();
            CancelInvoke();
        }

    } 
    private void ToggleLights()
    {
        foreach (Light light in lights)
        { 
            light.enabled = !light.enabled;
        }
    }
    private void TurnOffLights()
    {
        foreach (Light light in lights)
        {
            light.enabled = false;
        }
    }
}
