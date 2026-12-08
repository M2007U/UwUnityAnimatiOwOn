using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationOwOn_SkipFly : MonoBehaviour
{
    [SerializeField] GameObject MovingObject;
    [SerializeField] GameObject SpawnOrigin;

    [SerializeField] float SpawnRadius_Min;
    [SerializeField] float SpawnRadius_Cur;
    [SerializeField] float SpawnRadius_Max;

    [SerializeField] float Speed_Min;
    [SerializeField] Vector3 Speed_Cur;
    [SerializeField] float Speed_Max;

    [SerializeField] float Spin_Min;
    [SerializeField] Vector3 Spin_Cur;
    [SerializeField] float Spin_Max;


    // Start is called before the first frame update
    void Start(){}

    // Update is called once per frame
    void Update()
    {
        MovingObject.transform.position += Speed_Cur * Time.deltaTime;
        MovingObject.transform.Rotate(Spin_Cur * Time.deltaTime);
    }

    private void OnEnable()
    {
        Speed_Cur = Random.onUnitSphere * Random.Range(Speed_Min, Speed_Max);
        SpawnRadius_Cur = Random.Range(SpawnRadius_Min, SpawnRadius_Max);
        Spin_Cur = new Vector3(Random.Range(Spin_Min, Spin_Max), Random.Range(Spin_Min, Spin_Max), Random.Range(Spin_Min, Spin_Max));

        MovingObject.transform.position = SpawnOrigin.transform.position + Random.insideUnitSphere * SpawnRadius_Cur;
        MovingObject.transform.localRotation = Random.rotation;
    }
}
