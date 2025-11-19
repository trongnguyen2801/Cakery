using System;
using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;

namespace _GAME.Scripts.Level.LevelStrawberryCake
{
    public class BakingTrayItem : ArrangeOb
    {
        public override void Init(LevelStateCtrl levelCtrl)
        {
            base.Init(levelCtrl);
            posDefault.position = this.transform.position;
            _spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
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
            SetDefaultLayer();

            if (action != null) action?.Invoke();
        }

        private SpriteRenderer[] _spriteRenderers;
        protected override void OnMouseDown()
        {
            base.OnMouseDown();
            foreach (var t in _spriteRenderers)
            {
                t.sortingOrder += 12;
            }
        }

        public void DoFadeOutAllSprites()
        {
            _spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
            foreach (var t in _spriteRenderers)
            {
                t.DOFade(0f, 0.35f).SetEase(Ease.InOutQuad);
            }
        }
        public void DoFadeInAllSprites()
        {
            _spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
            foreach (var t in _spriteRenderers)
            {
                t.DOFade(1f, 0.35f).SetEase(Ease.InOutQuad);
            }
        }
        protected override void OnMouseUp()
        {
            base.OnMouseUp();
            foreach (var t in _spriteRenderers)
            {
                t.sortingOrder -= 12;
            }
        }
    
        private void DoFadeOutSprite(SpriteRenderer spriteRenderer)
        {
            spriteRenderer.DOFade(0f, 0.5f);
        }
    }
}