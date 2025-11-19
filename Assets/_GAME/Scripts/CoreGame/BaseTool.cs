using System;
using DG.Tweening;
using UnityEngine;

public class BaseTool : BaseOb
{
    [SerializeField] protected AudioClip soundToolRepeat;
    [SerializeField] protected float timeRepeatSound = 0.75f;
    [SerializeField] protected bool isVibration = false;
    [SerializeField] protected int vibraInten = 10;
    [SerializeField] protected float speedMove = 20f;
    protected float _timer = 0.75f;

    [HideInInspector] public int factorX = 1;


    protected override void OnMouseDown()
    {
        if (GameManager.GameState != GameState.Playing) return;
        if (lvCtrl == null) return;
        isDragging = true;
        lvCtrl.curToolOb = this;
        if (this == lvCtrl.curStepToolOb)
        {
            lvCtrl.isUsingCorrectTool = true;
        }
        else
        {
            lvCtrl.NumOfFailTool++;
            //AudioManager.Instance.PlaySFX(AudioClipId.ToolWrong);
            GameManager.Instance.uiManager.GetScreen<GamePlayScreen>().ActiveIconWrong();
        }
        if (Camera.main == null) return;
        offsetDistance = Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position;
        transform.localScale = pressScale;
        transform.rotation = Quaternion.Euler(pressRo);
        AudioManager.Instance.PlaySFX(pickUpSound);
    }

    protected override void OnMouseUp()
    {
        if (GameManager.GameState != GameState.Playing) return;
        isDragging = false;
        try
        {
            if (lvCtrl.isChooseToolLv && lvCtrl.isUsingCorrectTool == false)
            {
                MoveBack();
            }
            lvCtrl.isUsingCorrectTool = false;
        }
        catch (Exception ex)
        {
            Debug.Log(ex.Message);
        }
    }

    protected override void OnMouseDrag()
    {
        if (!isDragging) return;
        Camera cam = Camera.main;
        if (cam == null) return;
        if (GameManager.GameState != GameState.Playing) return;

        float heightBanner = 150f;
        Vector2 posTouch = Input.mousePosition;
        var limitPos = new Vector2(posTouch.x, heightBanner);
        if (posTouch.y < heightBanner) posTouch.y = heightBanner;

        var worldPosition = Camera.main.ScreenToWorldPoint(posTouch);
        var transformTool = transform;
        var position = transformTool.position;
        var screenWith = Screen.width;
        worldPosition.z = position.z;
        position = worldPosition - (Vector3)offsetDistance;
        
        transformTool.position = position;
    }

    public virtual void MoveBack()
    {
        MoveWithSpeedCallback(transform, defaultPosition, () =>
        {
            SetDefaultLayer();
            lvCtrl.isUsingCorrectTool = false;
        });
    }

    public virtual void MoveWithSpeed(Transform posA, Transform posB, float speed = default, bool canUseEnd = true, bool isActiveEnd = true)
    {
        gameObject.SetActive(true);
        base.isDragging = false;
        var col = this.GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        if (speed == default)
            speed = speedMove; // Default speed if not specified
        var duration = Vector3.Distance(posA.position, posB.position) / speed;
        transform.position = posA.position;
        transform.DOMove(posB.position, duration).SetEase(Ease.Linear).OnComplete(() =>
        {
            if (col != null) col.enabled = canUseEnd;
            gameObject.SetActive(isActiveEnd);

        });
    }

    public virtual void MoveWithSpeedCallback(Transform posA, Transform posB, Action action = null, float speed = default, bool canUseEnd = true, bool isActiveEnd = true)
    {
        //gameObject.SetActive(true);
        base.isDragging = false;
        var col = this.GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        if (speed == default)
            speed = speedMove; // Default speed if not specified
        var duration = Vector3.Distance(posA.position, posB.position) / speed;
        transform.position = posA.position;
        transform.DOMove(posB.position, duration).SetEase(Ease.Linear).OnComplete(() =>
        {
            if (col != null) col.enabled = canUseEnd;
            gameObject.SetActive(isActiveEnd);
            DOVirtual.DelayedCall(0, () => action?.Invoke());
        });
    }

    public override void Move(Vector3 s, Vector3 e, float time = 0.2f, Action action = null)
    {
        gameObject.SetActive(true);
        SetCanInterract(false);
        transform.position = s;
        transform.DOMove(e, time).SetEase(Ease.Linear).OnComplete(() =>
        {
            SetCanUseWithCol(true);
            gameObject.SetActive(true);
            DOVirtual.DelayedCall(0, () => action?.Invoke());
        });
    }

    public virtual void Move(Vector3 s, Vector3 e, float time = 0.2f,float delay = 0, Action action = null)
    {
        gameObject.SetActive(true);
        base.isDragging = false;
        var col = this.GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        transform.position = s;
        transform.DOMove(e, time).SetEase(Ease.Linear).OnComplete(() =>
        {
            if (col != null) col.enabled = true;
            gameObject.SetActive(true);
            DOVirtual.DelayedCall(0, () => action?.Invoke());
        }).SetDelay(delay);
    }
    protected void CallVibration()
    {
        if (!isVibration) return;
      // CallVibrate(vibra);
    }

    //    private void CallVibrate(int t = 7)
    //    {
    //        if (PlayerData.current != null)
    //            if (!PlayerData.current.settingData.vibrateState) return;
    //#if UNITY_ANDROID
    //        try
    //        {
    //            Vibration.VibrateAndroid(t);
    //        }
    //        catch (Exception e)
    //        {
    //            Console.WriteLine(e);
    //        }
    //#elif UNITY_IPHONE || UNITY_IOS
    //        try
    //        {
    //            Vibration.VibratePeek();
    //        }
    //        catch (Exception e)
    //        {
    //            Console.WriteLine(e);
    //        }
    //#endif
    //    }

    protected virtual void Update()
    {
        if (GameManager.GameState != GameState.Playing)
        {
            isDragging = false;
            return;
        }

        if (!isDragging) return;
        if (!lvCtrl.isUsingCorrectTool) return;
        CallVibration();
        _timer += Time.deltaTime;
        if (_timer < timeRepeatSound) return;

        AudioManager.Instance.PlaySFX(AudioManager.Instance.effectsSourceTool, soundToolRepeat);
        _timer = 0;
    }

    private void OnEnable()
    {
        _timer = timeRepeatSound;
    }


    public virtual float GetPerCentInStep()
    {
        return 0;
    }
}