using System;
using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;

namespace _GAME.Scripts.Level.LevelStrawberryCake
{
    public class StencilItem : ArrangeOb
    {
        public SpriteRenderer SpriteRenderer;
        public SpriteRenderer spriteStencilInBowl;
        public SpriteRenderer spriteOilInBowl;
        public override void Init(LevelStateCtrl levelCtrl)
        {
            base.Init(levelCtrl);
            posDefault.position = this.transform.position;
        }
        
        protected override void OnMouseDown()
        {
            base.OnMouseDown();
        }
    
        protected override void OnMouseUp()
        {
            base.OnMouseUp();
        }

        private void ChangeSpriteSnap()
        {
            SpriteRenderer.enabled = false;
            spriteStencilInBowl.DOFade(1f, 0.3f);
            spriteOilInBowl.DOFade(1f, 0.3f);
        }

        
        public override void MoveInMultiplePlaces(bool canPlacesManyTime = false, float timeMoving = 0.2f,
            Action action = null)
        {
            AudioManager.Instance.PlaySFX(putInToSound);
            if (posCorrect == null) posCorrect = posCorrects[0];
            Vector3 pos = posCorrect.position;
            transform.position = new Vector3(transform.position.x, transform.position.y, posCorrect.position.z);
            transform.DOMove(posCorrect.position, timeMoving).SetEase(Ease.InOutQuad);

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
            // SetDefaultLayer();
            ChangeSpriteSnap();
            if (action != null) action?.Invoke();
        }

        private void DoFadeOutSprite(SpriteRenderer spriteRenderer)
        {
            spriteRenderer.DOFade(0f, 0.5f);
        }
    }
}