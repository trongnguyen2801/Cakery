using _GAME.Scripts.Level.LevelStrawberryCake;
using DG.Tweening;
using UnityEngine;

public class StrawberryKnife : BaseTool
{
    [SerializeField] private Transform cuttingBoardCenter;
    [SerializeField] private float cuttingDistance = 1.5f;
    [SerializeField] private GameObject cuttingEffect;
    [SerializeField] private Sprite cuttingSpritePick;
    [SerializeField] private Sprite cuttingSpritePop;
    [SerializeField] private SpriteRenderer cuttingSpriteRenderer;

    [Header("Animation Settings")]
    [SerializeField] private float startRotation = 60f; // Góc bắt đầu
    [SerializeField] private float endRotation = -360f; // Góc kết thúc (xoay 1 vòng)
    [SerializeField] private float cutDuration = 1f; // Thời gian xoay

    private bool isCutting = false;
    private LevelStrawberryCake levelController;
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private Vector3 originalScale;
    
    public override void Init(LevelStateCtrl levelCtrl)
    {
        base.Init(levelCtrl);
        levelController = levelCtrl as LevelStrawberryCake;
        
        // Lưu vị trí ban đầu
        originalPosition = transform.position;
        originalRotation = transform.rotation;
        originalScale = transform.localScale;
    }
    
    protected override void OnMouseDown()
    {
        base.OnMouseDown();
        SetAllSprLayer();
        cuttingSpriteRenderer.sprite = cuttingSpritePick;
    }
    
    protected override void OnMouseUp()
    {
        base.OnMouseUp();

        if (CanCut())
        {
            PerformCut();
        }
        else
        {
            MoveBack();
        }
    }
    
    private bool CanCut()
    {
        if (isCutting || levelController == null) return false;
        
        // Check distance
        float distance = Vector2.Distance(transform.position, cuttingBoardCenter.position);
        if (distance > cuttingDistance) return false;
        
        // Check với cutting board manager
        return levelController.CanCutStrawberry();
    }
    
    private void PerformCut()
    {
        isCutting = true;
        col.enabled = false;
        
        Sequence cutSequence = DOTween.Sequence();
        
        cutSequence.Append(transform.DOMove(cuttingBoardCenter.position, 0.2f).SetEase(Ease.InOutQuad));
        cutSequence.Append(transform.DORotate(new Vector3(0, 0, startRotation), 0.1f).SetEase(Ease.OutQuad));
        cutSequence.Append(transform.DORotate(
            new Vector3(0, 0, endRotation), 
            cutDuration, 
            RotateMode.FastBeyond360
        ).SetEase(Ease.InOutQuad));
        
        cutSequence.InsertCallback(0.3f + cutDuration * 0.3f, () => 
        {
            AudioManager.Instance.PlaySFX(AudioClipId.Cutting);
            
            if (cuttingEffect != null)
            {
                GameObject effect = Instantiate(cuttingEffect, cuttingBoardCenter.position, Quaternion.identity);
                Destroy(effect, 1f);
            }
            
            levelController?.OnStrawberryCut();
        });
        
        cutSequence.AppendInterval(0.2f);
        cutSequence.AppendCallback(() =>
        {
            ResetKnife();
        });
    }
    
    private void ResetKnife()
    {
        Sequence resetSequence = DOTween.Sequence();
        
        resetSequence.Append(transform.DOMove(originalPosition, 0.3f).SetEase(Ease.InOutQuad));
        resetSequence.Join(transform.DORotate(originalRotation.eulerAngles, 0.3f).SetEase(Ease.InOutQuad));
        resetSequence.Join(transform.DOScale(originalScale, 0.3f).SetEase(Ease.InOutQuad));
        
        resetSequence.OnComplete(() =>
        {
            isCutting = false;
            col.enabled = true;
            SetDefaultLayer();
            cuttingSpriteRenderer.sprite = cuttingSpritePop;
        });
    }
    
    public void MoveBack(bool isMoving = true)
    {
        // Kill tất cả tweens đang chạy
        transform.DOKill();
        
        // Reset về trạng thái ban đầu
        Sequence resetSequence = DOTween.Sequence();
        
        resetSequence.Append(transform.DOMove(originalPosition, 0.3f).SetEase(Ease.InOutQuad));
        resetSequence.Join(transform.DORotate(originalRotation.eulerAngles, 0.3f).SetEase(Ease.InOutQuad));
        resetSequence.Join(transform.DOScale(originalScale, 0.3f).SetEase(Ease.InOutQuad));
        
        resetSequence.OnComplete(() =>
        {
            col.enabled = isMoving;
            SetDefaultLayer();
            isCutting = false;
        });
    }
}