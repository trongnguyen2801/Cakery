using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CleanTool : BaseTool
{
    public Vector2 offsetSpawn;
    public int erSize = 56;
    public HandleSpriteMask spriteMask;
    protected override void OnMouseDown()
    {
        base.OnMouseDown();
        SetAllSprLayer();
        ChangeAnim("using");
    }
    protected override void OnMouseUp()
    {
        base.OnMouseUp();
        BackDefaultState();
        ChangeAnim("default");
        AudioManager.Instance.StopSound(AudioManager.Instance.effectsSourceTool);
    }
    protected override void OnMouseDrag()
    {
        base.OnMouseDrag();
        if (spriteMask != null)
        {
            if (spriteMask.drawing)
            {
                anim.speed = 1f;
            }
            else
            {
                anim.speed = 0f;
            }
        }
    }
    protected override void Update()
    {
        if (spriteMask != null)
        {
            if (spriteMask.drawing)
                base.Update();
            else
            {
                _timer = timeRepeatSound;
            }
        }
        else
            base.Update();
    }
}
