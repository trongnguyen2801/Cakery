using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace _GAME.Scripts.Level.LevelStrawberryCake
{
    public class ButtonStartGrillerClickObj : ClickOb
    {
        public TextMeshProUGUI timer;
        public Canvas canvasTimer;

        private float currentTime;
        private Tween countdownTween;

        public SpriteRenderer lightGriller;
        
        [SerializeField] private SpriteRenderer open;
        [SerializeField] private SpriteRenderer close;
        
        public GameObject bakingtrayInGrillerOut;
        public GameObject bakingtrayInGrillerIn;
        public void SetupCanvasTimer()
        {
            canvasTimer.gameObject.SetActive(true);
            canvasTimer.renderMode = RenderMode.ScreenSpaceCamera;
            canvasTimer.worldCamera = Camera.main;
            canvasTimer.sortingOrder = 5;
            canvasTimer.planeDistance = 1000;
            canvasTimer.sortingLayerName = "Obj6";
            timer.transform.localPosition = new Vector3(0, 845, 0);
            timer.transform.localScale = new Vector3(2, 2, 2);
        }
        

        protected override void OnMouseDown()
        {
            AudioManager.Instance.PlaySFX(AudioClipId.ClickObj);
            transform.DORotate(new Vector3(0, 0, 90), 0.35f);
            StartCountdown(9);
        }
        
        public void StartCountdown(float duration)
        {
            if (countdownTween != null && countdownTween.IsActive())
                countdownTween.Kill();

            currentTime = duration;
            timer.text = Mathf.CeilToInt(currentTime).ToString();
            lightGriller.DOFade(1f, 0.75f);
            countdownTween = DOTween.To(() => currentTime, x =>
                {
                    currentTime = x;
                    timer.text = "00:0" + Mathf.CeilToInt(currentTime);

                    timer.transform.DOKill();
                    timer.transform.localScale = new Vector3(2,2,2) * 1.1f;
                    timer.transform.DOScale(2f, 0.3f).SetEase(Ease.OutBack);
                }, 0f, duration)
                .SetEase(Ease.Linear)
                .OnComplete(() =>
                {
                    lightGriller.DOFade(0f, 0.25f);
                    bakingtrayInGrillerIn.SetActive(true);
                    bakingtrayInGrillerOut.GetComponent<BakingTrayItem>().DoFadeOutAllSprites();
                    bakingtrayInGrillerIn.GetComponent<BakingTrayItem>().DoFadeInAllSprites();
                    bakingtrayInGrillerOut.SetActive(false);
                    isCompleted = true;
                    transform.DORotate(new Vector3(0, 0, 0), 0.35f);
                    close.DOFade(0,0.15f).OnComplete(() =>
                    {
                        close.gameObject.SetActive(false);
                        open.gameObject.SetActive(true);
                    });
                    open.DOFade(1,0.25f).OnComplete(() =>
                    {
                        isCompleted = true;
                    });
                });
        }
        protected override void OnMouseUp()
        {

        }
        protected override void OnMouseDrag()
        {

        }
    }
}