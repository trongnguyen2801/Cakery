using System;
using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;

namespace _GAME.Scripts.Level.LevelStrawberryCake
{
    public class StrawberryItem : ArrangeOb
    {
        [Header("Cutting Board Logic")]
        [SerializeField] private bool isCut = false;
        [SerializeField] private GameObject ObjStem;
        [SerializeField] private GameObject ObjStrawNotStem;
        [SerializeField] private GameObject cutIndicator;
        
        private bool isOnCuttingBoard = false;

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
            SetDefaultLayer();

            if (action != null) action?.Invoke();
        }
        public bool IsCut() => isCut;
        public bool IsOnCuttingBoard() => isOnCuttingBoard;
        
        public void SetCut(bool value)
        {
            isCut = value;
            
            if (value)
            {
                var spriteRenderer = GetComponent<SpriteRenderer>();
                if (spriteRenderer != null)
                    spriteRenderer.enabled = false;
                
                ObjStem.SetActive(true);
                ObjStrawNotStem.SetActive(true);
                DoFadeOutSprite(ObjStem.GetComponent<SpriteRenderer>());
            }
            
            if (cutIndicator != null)
                cutIndicator.SetActive(value);
            
            // Animation
            var anim = GetComponent<Animator>();
            if (anim != null && value)
            {
                anim.SetTrigger("Cut");
            }
            
            Debug.Log($"{gameObject.name} is now cut: {value}");
        }
        
        public void SetOnCuttingBoard(bool value)
        {
            isOnCuttingBoard = value;
        }

        private void DoFadeOutSprite(SpriteRenderer spriteRenderer)
        {
            spriteRenderer.DOFade(0f, 0.5f);
        }
        
    }
}