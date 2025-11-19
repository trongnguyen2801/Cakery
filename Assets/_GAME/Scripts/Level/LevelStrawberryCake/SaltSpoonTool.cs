using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace _GAME.Scripts.Level.LevelStrawberryCake
{
    public class SaltSpoonTool : ArrangeOb
    {
        [Header("Salt Scoop Animation")]
        [SerializeField] private float snapDuration = 0.3f;
        [SerializeField] private float moveToPos1Duration = 0.5f;
        [SerializeField] private float moveToPos2Duration = 0.5f;
        [SerializeField] private float delayAtPos0 = 0.2f;
        [SerializeField] private float delayAtPos1 = 0.3f;
        [SerializeField] private GameObject saltObj;
        [SerializeField] private GameObject spoonObj2;
        
        [Header("Auto Next Step")]
        [SerializeField] private float delayBeforeNextStep = 0.5f;

        public SpriteRenderer SpriteRenderer;

        private bool isScoopping = false;
        private bool hasScooped = false;

        public override void Init(LevelStateCtrl levelCtrl)
        {
            base.Init(levelCtrl);
            hasScooped = false;
            isScoopping = false;
        }

        protected override void OnMouseUp()
        {
            base.OnMouseUp();
            SpriteRenderer.sortingLayerName = "Obj1";
            SpriteRenderer.sortingOrder = 2;
            if (isArranged || isScoopping || hasScooped) return;
            if (CanSnapToJar())
            {
                SnapToJarAndScoop();
            }
        }
        
        private bool CanSnapToJar()
        {
            if (posCorrects == null || posCorrects.Count < 3)
            {
                return false;
            }
            
            if (!posCorrects[0].gameObject.activeSelf)
                return false;
            
            float distance = Vector2.Distance(transform.position, posCorrects[0].position);
            bool canSnap = distance < limitDistance;
            return canSnap;
        }
        
        private void SnapToJarAndScoop()
        {
            if (isScoopping) return;
            
            isScoopping = true;
            col.enabled = false;
            AudioManager.Instance.PlaySFX(putInToSound);
            
            Sequence scoopSequence = DOTween.Sequence();
            scoopSequence.Append(
                transform.DOMove(posCorrects[0].position, snapDuration)
                    .SetEase(Ease.OutQuad)
            );
            scoopSequence.Join(
                transform.DORotateQuaternion(posCorrects[0].rotation, snapDuration)
                    .SetEase(Ease.OutQuad)
            );
            scoopSequence.Join(
                transform.DOScale(posCorrects[0].localScale, snapDuration)
                    .SetEase(Ease.OutQuad)
            );
            scoopSequence.Append(
                transform.DOMove(posCorrects[1].position, moveToPos1Duration)
                    .SetEase(Ease.InOutQuad)
            );
            scoopSequence.Join(
                transform.DORotateQuaternion(posCorrects[1].rotation, moveToPos1Duration)
                    .SetEase(Ease.InOutQuad)
            );
            scoopSequence.Join(
                transform.DOScale(posCorrects[1].localScale, moveToPos1Duration)
                    .SetEase(Ease.InOutQuad)
            );
            scoopSequence.AppendCallback(() =>
            {
                if (saltObj != null)
                {
                    saltObj.SetActive(true);
                }
            });
            scoopSequence.AppendInterval(delayAtPos1);
            scoopSequence.Append(
                transform.DOMove(posCorrects[2].position, moveToPos2Duration)
                    .SetEase(Ease.InOutQuad)
            );
            scoopSequence.Join(
                transform.DORotateQuaternion(posCorrects[2].rotation, moveToPos2Duration)
                    .SetEase(Ease.InOutQuad)
            );
            scoopSequence.Join(
                transform.DOScale(posCorrects[2].localScale, moveToPos2Duration)
                    .SetEase(Ease.InOutQuad)
            );
            scoopSequence.OnComplete(OnScoopCompleted);
        }
        
        private void OnScoopCompleted()
        {
            isScoopping = false;
            hasScooped = true;
            isArranged = true;
            col.enabled = false;
            SetDefaultLayer();
            GameManager.Instance.uiManager.GetScreen<GamePlayScreen>().ActiveIconCorrect();
            DOVirtual.DelayedCall(0.1f, () =>
            {
                if (spoonObj2 != null)
                    spoonObj2.SetActive(true);
                gameObject.SetActive(false);
            });
        }
        
        protected override void OnMouseDown()
        {
            if (isScoopping)
                return;
            SpriteRenderer.sortingLayerName = "Obj1";
            SpriteRenderer.sortingOrder = 4;
            base.OnMouseDown();
        }

        protected override void OnMouseDrag()
        {
            if (isScoopping)
                return;
            
            base.OnMouseDrag();
        }
    }
}
