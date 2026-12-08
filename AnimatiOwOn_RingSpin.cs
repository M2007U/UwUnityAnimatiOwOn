using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatiOwOn_RingSpin : MonoBehaviour
{
    [SerializeField] GameObject MovingObject;
    [SerializeField] GameObject Origin;

    [SerializeField] float Hourglass_Min;
    [SerializeField] float Hourglass_Cur;
    [SerializeField] float Hourglass_Max;

    [SerializeField] float Theta_Min; //min starting angle
    [SerializeField] float Theta_Cur;
    [SerializeField] float Theta_Delta; //how many degrees it orbits in a second ?
    [SerializeField] float Theta_Max; //max starting angle

    [SerializeField] float Radius_Min;
    [SerializeField] float Radius_Cur;
    [SerializeField] float Radius_Max;

    [SerializeField] float Spin_Min;
    [SerializeField] Vector3 Spin_Cur;
    [SerializeField] float Spin_Max;

    void Start(){}

    private void Repick ()
    {
        Hourglass_Cur = Random.Range(Hourglass_Min, Hourglass_Max);
        Theta_Delta = Random.Range(Theta_Min, Theta_Max);
        Theta_Cur = Random.Range(0.0f, 2 * Mathf.PI);
        Radius_Cur = Random.Range(Radius_Min, Radius_Max);
        MovingObject.transform.localRotation = Random.rotation;
        Spin_Cur = new Vector3(Random.Range(0.0f, 360.0f), Random.Range(0.0f, 360.0f), Random.Range(0.0f, 360.0f));
    }

    private void OnEnable()
    {
        Repick();
    }

    void Update()
    {
        Hourglass_Cur = Hourglass_Cur - Time.deltaTime;

        if (Hourglass_Cur < 0)
        {
            Repick();
        }
        else
        {
            Theta_Cur = Theta_Cur + Theta_Delta * ( 180 / Mathf.PI ) * Time.deltaTime;
            MovingObject.transform.position = Origin.transform.position + new Vector3(Mathf.Cos(Theta_Cur) * Radius_Cur, Mathf.Sin(Theta_Cur) * Radius_Cur, 0);
            MovingObject.transform.Rotate(Spin_Cur * Time.deltaTime);
        }
    }


}
