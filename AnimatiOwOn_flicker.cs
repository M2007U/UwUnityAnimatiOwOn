using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatiOwOn_flicker : MonoBehaviour
{
    [SerializeField] float Interval = 0.5f;
    [SerializeField] bool whenOffObjectIsActive = false;
    [SerializeField] bool currentState = false;
    [SerializeField] List<GameObject> GameObjectsToFlicker;

    float Timer_Current = 0f;

    void SetObjectActiveDefault ()
    {
        currentState = whenOffObjectIsActive;
        for(int i = 0; i < GameObjectsToFlicker.Count; i++)
        {
            GameObjectsToFlicker[i].SetActive(whenOffObjectIsActive);
        }
    }

    private void Reset()
    {
        SetObjectActiveDefault();
        Timer_Current = Interval;
    }

    void Start()
    {
        Reset();
    }

    private void OnDisable()
    {
        Reset();
    }

    private void OnEnable()
    {
        Reset();
    }


    void Update()
    {
        Timer_Current -= Time.deltaTime;
        if(Timer_Current < 0)
        {
            Timer_Current = Interval;
            currentState = !currentState;
            for(int i = 0; i < GameObjectsToFlicker.Count ; i++)
            {
                GameObjectsToFlicker[i].SetActive(currentState);
            }
        }
    }
}
