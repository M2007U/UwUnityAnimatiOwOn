using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatiOwOn_SelfSpin : MonoBehaviour
{
    [SerializeField] GameObject Spinner;
    [SerializeField] Vector3 OriginalRotation;

    [SerializeField] float SpinMin; //spin speed max
    [SerializeField] float SpinMax; //spin speed min
    [SerializeField] float SpinCur; //current spin speed
    [SerializeField] Vector3 SpinAxis; //spinning around which axis ?

    [SerializeField] float HourglassFull = 1f;
    [SerializeField] float HourglassCur = 0f;

    void SpinAxisRandomize()
    {
        SpinAxis = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f));
        SpinAxis.Normalize();
    }

    void SpinSpeedRandomize()
    {
        SpinCur = Random.Range(SpinMin, SpinMax);
    }

    // Start is called before the first frame update
    void Start()
    {
        SpinAxisRandomize();
        SpinSpeedRandomize();
        HourglassCur = HourglassFull;
    }

    // Update is called once per frame
    void Update()
    {
        if (HourglassCur > 0)
        {
            HourglassCur -= Time.deltaTime;
            Spinner.transform.Rotate(SpinAxis, SpinCur * Time.deltaTime);
        }
        else
        {
            HourglassCur += HourglassFull;
            SpinAxisRandomize();
            SpinSpeedRandomize();
        }
    }

    private void OnDisable()
    {
        Spinner.transform.localRotation = Quaternion.Euler(OriginalRotation);
    }
}
