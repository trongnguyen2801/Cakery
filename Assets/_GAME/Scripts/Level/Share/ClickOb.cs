using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClickOb : BaseOb
{
    public bool isCompleted;
    override protected void OnMouseDown()
    {
        if (GameManager.GameState != GameState.Playing) return;
        AudioManager.Instance.PlaySFX(pickUpSound);
    }
    override protected void OnMouseUp()
    {
    }
    override protected void OnMouseDrag()
    {
    }
}
