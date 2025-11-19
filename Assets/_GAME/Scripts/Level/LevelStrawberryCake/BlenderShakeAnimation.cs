using DG.Tweening;
using UnityEngine;
public class BlenderShakeAnimation : MonoBehaviour
{
    [Header("Shake Settings")]
    [SerializeField] private float shakeDuration = 2f;
    [SerializeField] private float shakeStrength = 0.1f;
    [SerializeField] private int shakeVibrato = 20;
    [SerializeField] private float shakeRandomness = 90f;
    
    [Header("Rotation Shake (Optional)")]
    [SerializeField] private bool enableRotationShake = true;
    [SerializeField] private float rotationStrength = 2f;
    
    [Header("Loop Settings")]
    [SerializeField] private bool loopShake = false;
    
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private Tweener shakeTween;
    private Tweener rotationTween;

    private void Awake()
    {
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;
    }
    public void StartShake()
    {
        StopShake();
        shakeTween = transform.DOShakePosition(
            shakeDuration,
            shakeStrength,
            shakeVibrato,
            shakeRandomness,
            false,
            true
        );
        if (loopShake)
        {
            shakeTween.SetLoops(-1, LoopType.Restart);
        }
        if (enableRotationShake)
        {
            rotationTween = transform.DOShakeRotation(
                shakeDuration,
                new Vector3(0, 0, rotationStrength),
                shakeVibrato,
                shakeRandomness,
                true
            );
            
            if (loopShake)
            {
                rotationTween.SetLoops(-1, LoopType.Restart);
            }
        }
    }
    public void StartShake(float duration)
    {
        StopShake();
        
        shakeTween = transform.DOShakePosition(
            duration,
            shakeStrength,
            shakeVibrato,
            shakeRandomness,
            false,
            true
        ).OnComplete(() =>
        {
            ResetPosition();
        });
        
        if (enableRotationShake)
        {
            rotationTween = transform.DOShakeRotation(
                duration,
                new Vector3(0, 0, rotationStrength),
                shakeVibrato,
                shakeRandomness,
                true
            ).OnComplete(() =>
            {
                ResetRotation();
            });
        }
    }
    public void StopShake()
    {
        if (shakeTween != null)
        {
            shakeTween.Kill();
            shakeTween = null;
        }
        
        if (rotationTween != null)
        {
            rotationTween.Kill();
            rotationTween = null;
        }
        
        ResetPosition();
        ResetRotation();
    }
    private void ResetPosition()
    {
        transform.DOLocalMove(originalPosition, 0.2f).SetEase(Ease.OutQuad);
    }
    private void ResetRotation()
    {
        transform.DOLocalRotateQuaternion(originalRotation, 0.2f).SetEase(Ease.OutQuad);
    }

    private void OnDestroy()
    {
        StopShake();
    }
}
