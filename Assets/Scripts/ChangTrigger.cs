using System.Collections;
using System.Collections.Generic;

using UnityEngine;

[RequireComponent(typeof(ModelCtrl))]
public class ChangTrigger : MonoBehaviour
{
    [SerializeField] private KeyCode nextCode = KeyCode.D;
    [SerializeField] private KeyCode previousCode = KeyCode.A;

    private ModelCtrl modelCtrl;

    private void Start()
    {
        modelCtrl = GetComponent<ModelCtrl>();
    }
    private void Update()
    {
        if (Input.GetKeyDown(nextCode))
        {
            modelCtrl.Previous();
        }
        if (Input.GetKeyDown(previousCode))
        {
            modelCtrl.Next();
        }
    } 
}
