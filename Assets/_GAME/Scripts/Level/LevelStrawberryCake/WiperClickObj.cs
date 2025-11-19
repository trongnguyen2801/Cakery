using DG.Tweening;
using UnityEngine;

namespace _GAME.Scripts.Level.LevelStrawberryCake
{
    public class WiperClickObj : ClickOb
    {
        [SerializeField] private GameObject _wiperOb;
        [SerializeField] bool openWiperOb = false;
        protected override void OnMouseDown()
        {
            AudioManager.Instance.PlaySFX(AudioClipId.ClickObj);
            if (!openWiperOb)
            {
                _wiperOb.transform.DORotate(new Vector3(0, 0, 90f),0.5f).OnComplete(() =>
                {
                    isCompleted = true;
                });
            }
            else
            {
                _wiperOb.transform.DORotate(new Vector3(0, 0, 0f),0.5f).OnComplete(() =>
                {
                    isCompleted = true;
                });
            }
        }
        protected override void OnMouseUp()
        {

        }
        protected override void OnMouseDrag()
        {

        }
    }
}