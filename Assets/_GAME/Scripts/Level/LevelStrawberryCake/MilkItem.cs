using System;
using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;

namespace _GAME.Scripts.Level.LevelStrawberryCake
{
    public class MilkItem : ArrangeOb
    {
        public Transform milkTransformMove;
        public SpriteRenderer milkSprite;
        public SpriteRenderer spriteMain;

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

            if (action != null) action?.Invoke();
        }

        public void SetDefaultLayer()
        {
            spriteMain.sortingLayerName = "Obj1";
            spriteMain.sortingOrder = 1;
            milkSprite.sortingLayerName = "Obj1";
            milkSprite.sortingOrder = 2;
        }
        
        protected override void OnMouseDown()
        {
            base.OnMouseDown();
            spriteMain.sortingLayerName = "Obj1";
            spriteMain.sortingOrder = 10;
            milkSprite.sortingLayerName = "Obj1";
            milkSprite.sortingOrder = 11;
        }

        private void DoFadeOutSprite(SpriteRenderer spriteRenderer)
        {
            spriteRenderer.DOFade(0f, 0.5f);
        }
    }
}