using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

namespace _GAME.Scripts.Level.LevelStrawberryCake
{
    public class ButtonCloseGrillerClickObj : ClickOb
    {
        [SerializeField] private SpriteRenderer open;
        [SerializeField] private SpriteRenderer close;
        protected override void OnMouseDown()
        {
            AudioManager.Instance.PlaySFX(AudioClipId.ClickObj);
            open.gameObject.SetActive(true);

            close.DOFade(0,0.15f).OnComplete(() =>
            {
                close.gameObject.SetActive(true);
            });
            open.DOFade(1,0.25f).OnComplete(() =>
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