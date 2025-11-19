using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

namespace _GAME.Scripts.Level.LevelStrawberryCake
{
    public class ButtonBlendMachineClickObj : ClickOb
    {
        [SerializeField] public Transform arrow;
        public GameObject drillMotor;
        [SerializeField] public SpriteRenderer btnJoint;
        [SerializeField] public Sprite jointUp;
        [SerializeField]  Sprite jointDown;

        public bool onClickDown = false;

        protected override void OnMouseDown()
        {
            AudioManager.Instance.PlaySFX(AudioClipId.ClickObj);
            Sequence seq = DOTween.Sequence();
            DrillAnimationPlay();
            onClickDown = true;
            seq.Append(arrow.transform.DORotate(new Vector3(0, 0, 0f),2f).OnComplete(() =>
            {
                isCompleted = true;
                SetCanUseWithCol(false);
            }));
        }

        private void DrillAnimationPlay()
        {
            drillMotor.transform.DOLocalRotate(
                    new Vector3(0, -5000, 0), 2, RotateMode.FastBeyond360
                )
                .SetEase(Ease.Linear)
                .OnComplete(() =>
                {
                    drillMotor.transform.localEulerAngles = new Vector3(0, 0, 0);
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