using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AnimatiOwOn_Jump : MonoBehaviour
{
    [SerializeField] GameObject Jumper;
    [SerializeField] GameObject Origin;
    [SerializeField] float JumpRadius; //how high it jumps ?
    [SerializeField] float JumpFreq; //how many jumps in a second ?
    [SerializeField] float JumpPhase; //how much jumping does it has done jumping ?
    [SerializeField] float JumpTheta; //angle keep track

    [SerializeField] Vector3 Scale_Original;
    [SerializeField] Vector3 Scale_Squished_WhenHigh;
    [SerializeField] Vector3 Scale_Squished_WhenLow;
    

    // Start is called before the first frame update
    void Start()
    {
        JumpTheta = 0;
    }

    private void OnEnable()
    {
        JumpTheta = JumpPhase;
    }

    // Update is called once per frame
    void Update()
    {
        JumpTheta += JumpFreq * Time.deltaTime;
        float CurrentSinVal = Mathf.Abs(Mathf.Sin(JumpTheta * Mathf.PI)); //from 0 to 1, perfect for LERPing

        //when y = 0, scale = (+,-,+)
        //when y = 1, scale = (-,+,-)

        Jumper.transform.localScale =  Vector3.Lerp(Scale_Squished_WhenLow, Scale_Squished_WhenHigh, CurrentSinVal);
        Jumper.transform.position = Origin.transform.position + new Vector3( 0 , CurrentSinVal * JumpRadius , 0 );
    }

    private void OnDisable()
    {
        Jumper.transform.localScale = Scale_Original;
        Jumper.transform.position = Origin.transform.position;
    }
}
