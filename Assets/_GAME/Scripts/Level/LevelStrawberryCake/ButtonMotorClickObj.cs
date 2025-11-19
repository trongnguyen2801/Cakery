using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

namespace _GAME.Scripts.Level.LevelStrawberryCake
{
    public class ButtonMotorClickObj : ClickOb
    {
        [SerializeField] private GameObject _buttonMotor;
        [SerializeField] private GameObject arrowButtonMotor;
        protected override void OnMouseDown()
        {
            AudioManager.Instance.PlaySFX(AudioClipId.ClickObj);
            
            arrowButtonMotor.transform.DORotate(new Vector3(0, 0, 90f),0.5f).OnComplete(() =>
            {
                isCompleted = true;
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