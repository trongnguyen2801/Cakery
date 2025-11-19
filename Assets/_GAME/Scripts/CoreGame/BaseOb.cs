using DG.Tweening;
using System;
using UnityEngine;

public class BaseOb : BaseRootOb
{
    public LevelStateCtrl lvCtrl;
    [SerializeField] protected Collider2D col;
    [SerializeField] protected Rigidbody2D rig;
    [SerializeField] protected AudioClipId pickUpSound;
    [SerializeField] protected AudioClipId putDownSound;
    [SerializeField] protected Transform defaultPosition, startPos;
    [SerializeField] protected Vector3 defaultScale = new(1f, 1f, 1f);
    [SerializeField] protected Vector3 pressScale = new(1.2f, 1.2f, 1f);
    [SerializeField] protected Vector3 pressRo = new(0f, 0f, 0f);
    protected Quaternion defaultRo;

    protected Vector2 lastPos, curPos;
    protected Vector2 offsetDistance;
    [HideInInspector] public bool isDragging;

    public virtual void Init(LevelStateCtrl levelCtrl)
    {
        lvCtrl = levelCtrl;
        col = GetComponent<Collider2D>();
        rig = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        defaultScale = transform.localScale;
        defaultRo = transform.localRotation;
        transform.localScale = defaultScale;
        InitDefaultLayer();
    }

    public virtual void Appear()
    {
    }

    public virtual void DisAppear()
    {
    }

    public virtual void SetCanUseWithCol(bool canUse)
    {
        col.enabled = canUse;
    }

    public virtual void SetCanDrag(bool canDrag)
    {
        isDragging = canDrag;
    }

    public virtual void SetCanInterract(bool canInterract)
    {
        if (col != null) col.enabled = canInterract;
        isDragging = canInterract;
    }

    protected virtual void OnMouseDown()
    {
        if (GameManager.GameState != GameState.Playing) return;
        AudioManager.Instance.PlaySFX(pickUpSound);
        isDragging = true;
        if (lvCtrl != null) lvCtrl.curBaseOb = this;

        if (Camera.main != null)
            lastPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        offsetDistance = Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position;
        transform.localScale = pressScale;
        transform.rotation = Quaternion.Euler(pressRo);
    }

    protected virtual void OnMouseUp()
    {
        if (GameManager.GameState != GameState.Playing) return;
        isDragging = false;
        if (Camera.main != null)
            curPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
    }

    protected virtual void OnMouseDrag()
    {
        if (GameManager.GameState != GameState.Playing) return;
        if (!isDragging) return;
        if (Camera.main == null) return;
        var worldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        worldPosition.z = transform.position.z;
        var pos = worldPosition - (Vector3)offsetDistance + (Vector3)_offSetDrag;
        if (rig != null)
            rig.MovePosition(pos);
        else
            transform.position = pos;
    }

    public virtual void BackDefaultState(Action action = null)
    {
        AudioManager.Instance.PlaySFX(putDownSound);
        transform.localScale = defaultScale;
        transform.rotation = defaultRo;
        if (action != null) action?.Invoke();
    }

    public virtual void Move(Vector3 s, Vector3 e, float dur = 0.5f, Action completed = null)
    {
        SetCanInterract(false);
        transform.position = s;
        transform.DOMove(e, dur)
            .OnComplete(() =>
            {
                SetCanInterract(true);
                if (completed != null) completed?.Invoke();
            });
    }

    public virtual void MoveBack(Action completed = null)
    {
        Move(transform.position, defaultPosition.position, 0.5f, () =>
        {
            BackDefaultState();
            if (completed != null) completed?.Invoke();
        });
    }

    public void MoveOutFollowDir(float force = 5f)
    {
        var dir = (curPos - lastPos).normalized * force;
        if (gameObject.activeSelf)
            gameObject.GetComponent<Rigidbody2D>().linearVelocity = dir;
    }

    public void MoveOutUpOrDown(float force)
    {
        var dir = (curPos - lastPos).normalized;
        if (curPos.y > lastPos.y)
            dir = Vector2.up;
        else if (curPos.y <= lastPos.y)
            dir = Vector2.down;
        if (gameObject.activeSelf)
            gameObject.GetComponent<Rigidbody2D>().linearVelocity = dir * force;
    }

    protected virtual void OnTriggerEnter2D(Collider2D col)
    {
        //if (!col.CompareTag("Edge")) return;
        //Debug.Log("Trigger DeActive baseOb");
        //gameObject.SetActive(false);
    }
}
