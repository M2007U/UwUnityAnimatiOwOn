using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatiOwOn_LightTrigger : MonoBehaviour
{
    [SerializeField] Light PointLight;
    [SerializeField] float DecayRate = 0.5f;
    [SerializeField] float MinBrightness = 0f;
    [SerializeField] float MaxBrightness = 1f;
    bool AllowSwitch = false;


    
    void Start()
    {
        
    }

    private void OnEnable()
    {
        if (AllowSwitch)
        {
            PointLight.intensity = MaxBrightness;
            AllowSwitch = false;
        }
        else
        {
            //light is already on, ignore
        }

    }

    void Update()
    {
        if (PointLight.intensity <= MinBrightness)
        {
            AllowSwitch = true; //ready for the next trigger
            //this.gameObject.SetActive(false);
        }
        else
        {
            AllowSwitch = false;
            PointLight.intensity -= Mathf.Abs(DecayRate) * Time.deltaTime;
        }
    }
    private void OnDisable()
    {
        AllowSwitch = true; //ready for the next trigger
        PointLight.intensity = MinBrightness;
    }
}
