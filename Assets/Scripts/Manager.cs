using System.Collections;
using System.Collections.Generic;

using UnityEngine;

[RequireComponent(typeof(ModelCtrl))]
public class Manager : MonoBehaviour
{
    [SerializeField] private KeyCode nextCode = KeyCode.S;
    [SerializeField] private KeyCode previousCode = KeyCode.W;
    [SerializeField] private Loading loading;
    [SerializeField] private ModelCtrl modelCtrl;

    private void Update()
    {
        if (Input.GetKeyDown(nextCode))
        {
            loading.ShowLoading(OnStartChangeNext);
        }
        if (Input.GetKeyDown(previousCode))
        {
            loading.ShowLoading(OnStartChangePrevious);
        }
    }

    private void OnStartChangeNext()
    {
        modelCtrl.StartChangeNext(loading.OnChanged);
    }
    private void OnStartChangePrevious()
    {
        modelCtrl.StartChangePrevious(loading.OnChanged);
    }
}