using System;
using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using Sequence = DG.Tweening.Sequence;

namespace _GAME.Scripts.Level.LevelStrawberryCake
{
    public class EggItem : ArrangeOb
    {
        [SerializeField] public SpriteRenderer mainEggSprite;
        [SerializeField] public SpriteRenderer leftEggSprite;
        [SerializeField] public SpriteRenderer rightEggSprite;
        [SerializeField] public SpriteRenderer middleEggSprite;
        [SerializeField] public SpriteRenderer right2EggSprite;
        
        [Header("Crack Animation Settings")]
        [SerializeField] private float crackDuration = 0.5f;
        [SerializeField] private float rightShellMoveDistance = 0.5f;
        [SerializeField] private float rightShellRotation = 45f;

        public override void Init(LevelStateCtrl levelCtrl)
        {
            base.Init(levelCtrl);
            posDefault.position = this.transform.position;
        }
        
        public override void MoveInMultiplePlaces(bool canPlacesManyTime = false, float timeMoving = 0.2f,
            Action action = null)
        {
            AudioManager.Instance.PlaySFX(putInToSound);
            
            if (posCorrect == null) posCorrect = posCorrects[0];
            Vector3 pos = posCorrect.position;
            transform.position = new Vector3(transform.position.x, transform.position.y, posCorrect.position.z);
            
            transform.DOMove(posCorrect.position, timeMoving)
                .SetEase(Ease.InOutQuad)
                .OnComplete(() =>
                {
                    PlayCrackAnimation(action);
                });

            Vector3 scale = posCorrect.localScale;
            transform.localScale = scale;

            Quaternion ro = posCorrect.rotation;
            transform.localRotation = ro;

            if (!canPlacesManyTime)
            {
                col.enabled = false;
                isDragging = false;
            }

            isArranged = true;
            posCorrect.gameObject.SetActive(false);
            SetDefaultLayer();
        }
        private void PlayCrackAnimation(Action callback = null)
        {
            Sequence crackSeq = DOTween.Sequence();
            if (mainEggSprite != null)
            {
                crackSeq.AppendInterval(0.3f);
                crackSeq.AppendCallback(() =>
                {
                    mainEggSprite.DOFade(0,0f);
                    leftEggSprite.gameObject.SetActive(true);
                    rightEggSprite.gameObject.SetActive(true);
                    middleEggSprite.gameObject.SetActive(true);
                });
            }
            if (rightEggSprite != null && right2EggSprite != null)
            {
                Vector3 targetPos = right2EggSprite.transform.position;
                Quaternion targetRot = right2EggSprite.transform.rotation;
                
                crackSeq.Join(
                    rightEggSprite.transform.DOMove(targetPos, crackDuration)
                        .SetEase(Ease.OutQuad)
                );
                
                crackSeq.Join(
                    rightEggSprite.transform.DORotateQuaternion(targetRot, crackDuration)
                        .SetEase(Ease.OutQuad)
                );
            }
            if (middleEggSprite != null)
            {
                crackSeq.Insert(0.75f, 
                    middleEggSprite.DOFade(0f, 0.2f)
                        .OnComplete(() =>
                        {
                            leftEggSprite.DOFade(0,0.2f);
                            rightEggSprite.DOFade(0,0.2f);
                            middleEggSprite.gameObject.SetActive(false);
                        })
                );
            }
            crackSeq.OnComplete(() =>
            {
                callback?.Invoke();
            });
        }
        
        private void DoFadeOutSprite(SpriteRenderer spriteRenderer)
        {
            spriteRenderer.DOFade(0f, 0.5f);
        }
    }
}