using DG.Tweening;
using UnityEngine;

namespace _GAME.Scripts.Level.LevelStrawberryCake
{
    public class WhiskStirTool : BaseTool
    {
        [Header("Whisk Stir Settings")]
        [SerializeField] private Transform bowlCenter;
        [SerializeField] private float stirRadius = 1f;
        [SerializeField] private float requiredStirTime = 2f;
        [SerializeField] private float minMoveDistance = 0.01f;
        
        [Header("Visual Feedback")]
        [SerializeField] private GameObject stirEffect;
        [SerializeField] private SpriteRenderer whiskSprite;
        
        [Header("Rotation Settings")]
        // [SerializeField] private float dragRotationZ = 45f;
        [SerializeField] private float rotationSpeed = 0.2f;
        
        private bool isStirring = false;
        private float currentStirTime = 0f;
        private Vector3 lastPosition;
        private Quaternion originalRotation;
        private Tweener autoRotationTween;
        
        private LevelStrawberryCakeState34 levelController;

        public override void Init(LevelStateCtrl levelCtrl)
        {
            base.Init(levelCtrl);
            levelController = levelCtrl as LevelStrawberryCakeState34;
            
            currentStirTime = 0f;
            isStirring = false;
            
            originalRotation = transform.rotation;
            
            if (stirEffect != null)
                stirEffect.SetActive(false);
        }

        protected override void OnMouseDown()
        {
            base.OnMouseDown();
            lastPosition = transform.position;
            SetAllSprLayer();
            
            transform.DOScale(transform.localScale, rotationSpeed);
            // transform.DORotate(new Vector3(0, 0, dragRotationZ), rotationSpeed)
            //     .SetEase(Ease.OutQuad);
        }

        protected override void OnMouseDrag()
        {
            base.OnMouseDrag();
            
            if (!isDragging) return;

            ClampPositionToBowl();
            
            float movedDistance = Vector2.Distance(transform.position, lastPosition);
            
            if (movedDistance > minMoveDistance)
            {
                if (!isStirring)
                {
                    StartStirring();
                }
                
                currentStirTime += Time.deltaTime;
                UpdateStirProgress();
                
                if (currentStirTime % 0.5f < Time.deltaTime)
                {
                    // AudioManager.Instance.PlaySFX(AudioClipId.Whisk);
                }
            }
            else
            {
                if (isStirring)
                {
                    StopStirring();
                }
            }
            
            lastPosition = transform.position;
        }

        protected override void OnMouseUp()
        {
            base.OnMouseUp();
            
            if (isStirring)
            {
                StopStirring();
            }
            
            transform.DOScale(transform.localScale / 1f, rotationSpeed);
            transform.DORotate(originalRotation.eulerAngles, rotationSpeed)
                .SetEase(Ease.OutQuad);
            
            if (currentStirTime < requiredStirTime)
            {
                SetDefaultLayer();
            }
            else
            {
                CompleteStirring();
            }
        }

        private void ClampPositionToBowl()
        {
            if (bowlCenter == null) return;
            
            Vector2 direction = transform.position - bowlCenter.position;
            float distance = direction.magnitude;
            
            if (distance > stirRadius)
            {
                Vector2 clampedPosition = (Vector2)bowlCenter.position + direction.normalized * stirRadius;
                transform.position = new Vector3(clampedPosition.x, clampedPosition.y, transform.position.z);
            }
        }

        private void StartStirring()
        {
            isStirring = true;
            
            if (stirEffect != null)
            {
                stirEffect.SetActive(true);
            }
            
            // AudioManager.Instance.PlaySFX(AudioClipId.Whisk);
        }

        private void StopStirring()
        {
            isStirring = false;
            
            if (stirEffect != null)
            {
                stirEffect.SetActive(false);
            }
            if (autoRotationTween != null)
            {
                autoRotationTween.Kill();
                autoRotationTween = null;
                
                if (whiskSprite != null)
                {
                    whiskSprite.transform.DORotate(Vector3.zero, 0.3f).SetEase(Ease.OutQuad);
                }
            }
        }

        private void UpdateStirProgress()
        {
            if (levelController != null)
            {
                float progress = Mathf.Clamp01(currentStirTime / requiredStirTime);
                levelController.SetWhiskProgress(progress);
            }
        }

        private void CompleteStirring()
        {
            if (levelController != null)
            {
                levelController.OnWhiskCompleted();
            }
            
            StopStirring();
            
            transform.DOScale(Vector3.one, 0.3f);
            SetDefaultLayer();
            col.enabled = false;
        }

        public void ResetWhisk()
        {
            currentStirTime = 0f;
            isStirring = false;
            isDragging = false;
            
            if (stirEffect != null)
                stirEffect.SetActive(false);
            
            if (autoRotationTween != null)
            {
                autoRotationTween.Kill();
                autoRotationTween = null;
            }
        }

        private void OnDestroy()
        {
            if (autoRotationTween != null)
            {
                autoRotationTween.Kill();
            }
        }
    }
}
