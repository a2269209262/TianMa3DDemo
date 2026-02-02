using RenderHeads.Media.AVProVideo;

using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;

public class ModelCtrl : MonoBehaviour
{
    [SerializeField] private bool isEqual;
    [SerializeField] private List<ModelInfo> modelList;

    private int index;
    private Coroutine coroutine;

    private void OnEnable()
    {
        index = 0;
        SetModel();
    }

    private void SetModel()
    {
        for (int i = 0; i < modelList.Count; i++)
        {
            if (isEqual)
            {
                foreach (var item in modelList[i].objList)
                {
                    item.SetActive(i == index);
                }
                foreach (var item in modelList[i].mpList)
                {
                    item.gameObject.SetActive(i == index);
                }
            }
            else
            {
                foreach (var item in modelList[i].objList)
                {
                    item.SetActive(i >= index);
                }
                foreach (var item in modelList[i].mpList)
                {
                    item.gameObject.SetActive(i >= index);
                    if (!item.gameObject.activeSelf)
                    {
                        item.Stop();
                    }
                }
            }

        }
    }

    public void Previous()
    {
        index--;
        if (index < 0)
        {
            index = modelList.Count - 1;
        }
        SetModel();
    }

    public void Next()
    {
        index++;
        if (index >= modelList.Count)
        {
            index = 0;
        }
        SetModel();
    }

    public void SetModel(int index)
    {
        this.index = index;
        if (this.index >= modelList.Count)
        {
            this.index = 0;
        }
        else if (this.index < 0)
        {
            this.index = modelList.Count - 1;
        }
        SetModel();
    }

    public void StartChangeNext(UnityAction OnChanged)
    {
        if (coroutine != null)
        {
            StopCoroutine(coroutine);
        }
        Next();
        coroutine = StartCoroutine(OnStartChange(OnChanged));

    }

    public void StartChangePrevious(UnityAction OnChanged)
    {
        if (coroutine != null)
        {
            StopCoroutine(coroutine);
        }
        Previous();
        coroutine = StartCoroutine(OnStartChange(OnChanged));

    }

    private IEnumerator OnStartChange(UnityAction OnChanged)
    {

        yield return null;
        foreach (var item in modelList[index].mpList)
        {
            while (!(item.Info != null && item.Control.CanPlay()))
            {
                yield return null;
            }
            item.Control.Rewind();
        }
        OnChanged?.Invoke();
    }
}


[Serializable]
public class ModelInfo
{
    public List<GameObject> objList;
    public List<MediaPlayer> mpList;
}