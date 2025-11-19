using System;
using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using Sequence = DG.Tweening.Sequence;

namespace _GAME.Scripts.Level.LevelStrawberryCake
{
    public class BowlStrawberryItem : ArrangeOb
    {
        public Transform tranformDefaultMove;
        public SpriteRenderer strawberrySprite;
        public SpriteRenderer strawberryBowl1Sprite;
        public SpriteRenderer strawberryBowl2Sprite;

        public Transform transMove1;
        public Transform transMove3;
        
        [Header("Animation Settings")]
        [SerializeField] private float rotationDuration = 0.35f;
        [SerializeField] private float moveDuration = 0.35f;
        [SerializeField] private float waitDuration = 0.25f;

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
                    PlayPouringAnimation(action);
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
        
        private void PlayPouringAnimation(Action callback = null)
        {
            Sequence pourSeq = DOTween.Sequence();
            if (transMove1 != null)
            {
                pourSeq.Append(
                    transform.DOMove(transMove1.position, moveDuration)
                        .SetEase(Ease.InOutQuad)
                );
                
                pourSeq.Join(
                    transform.DORotateQuaternion(transMove1.rotation, moveDuration)
                        .SetEase(Ease.InOutQuad)
                );
                pourSeq.Append(strawberryBowl1Sprite.DOFade(1f, 0.3f));
                pourSeq.Join(strawberrySprite.transform.DOScale(0.75f, 0.2f));
                pourSeq.Append(
                    transform.DORotateQuaternion(new Quaternion(0,0,0,0), moveDuration)
                        .SetEase(Ease.InOutQuad)
                );

            }
            if (transMove3 != null)
            {
                pourSeq.Append(
                    transform.DOMove(transMove3.position, moveDuration)
                        .SetEase(Ease.InOutQuad)
                );
                pourSeq.Join(
                    transform.DORotateQuaternion(transMove3.rotation, rotationDuration)
                        .SetEase(Ease.InOutQuad)
                );
                pourSeq.Append(strawberryBowl2Sprite.DOFade(1f, 0.2f));
                pourSeq.Append(strawberrySprite.DOFade(0f, 0.2f));
            }
            if (tranformDefaultMove != null)
            {
                pourSeq.Append(
                    transform.DOMove(tranformDefaultMove.position, moveDuration)
                        .SetEase(Ease.InOutQuad)
                );
                
                pourSeq.Join(
                    transform.DORotateQuaternion(tranformDefaultMove.rotation, moveDuration)
                        .SetEase(Ease.InOutQuad)
                );
            }
            pourSeq.OnComplete(() =>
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