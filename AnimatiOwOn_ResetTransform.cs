using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatiOwOn_ResetTransform : MonoBehaviour
{
    [SerializeField] GameObject[] GameObjects;
    [SerializeField] GameObject[] ResetTransforms;

    // Start is called before the first frame update
    void Start(){}

    private void OnEnable()
    {
        for(int i = 0; i < GameObjects.Length; i++)
        {
            GameObjects[i].transform.position = ResetTransforms[i].transform.position;
            GameObjects[i].transform.rotation = ResetTransforms[i].transform.rotation;
            GameObjects[i].transform.localScale = ResetTransforms[i].transform.localScale;
        }
    }
}
