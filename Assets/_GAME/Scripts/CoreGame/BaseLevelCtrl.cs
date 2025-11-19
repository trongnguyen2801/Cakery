using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;

public class BaseLevelCtrl : MonoBehaviour
{
    public LevelStateCtrl CurInstanceStateLv;
    public List<LevelStateCtrl> levelCtrlStates = new List<LevelStateCtrl>();
    protected int curStateIndex = 0;

    public virtual void Init()
    {
        curStateIndex = 0;
        int levelStateCount = levelCtrlStates.Count;
        if (levelCtrlStates.Count == 0)
        {
            Debug.LogError("LevelCtrlState is empty, please add level states to the list.");
            return;
        }
        else if (levelStateCount >= 1)
        {
            levelCtrlStates[levelStateCount - 1].isLastState = true;
        }
        CurInstanceStateLv = levelCtrlStates[curStateIndex];
        CurInstanceStateLv.Init(this);
    }

    public virtual void OnChangeNextState()
    {
        curStateIndex++;
        if (curStateIndex >= levelCtrlStates.Count)
        {
            Debug.LogWarning("No more states to change to.");
            return;
        }
        CurInstanceStateLv = levelCtrlStates[curStateIndex];
        CurInstanceStateLv.Init(this);
    }
    public virtual void ChangeState(Action<LevelStateCtrl, LevelStateCtrl> changeStateAction)
    {
        var curState = CurInstanceStateLv;
        var nextState = levelCtrlStates[curStateIndex + 1];
        Debug.Log("1Change Next state ctrl");
        changeStateAction?.Invoke(curState, nextState);
    }
}
