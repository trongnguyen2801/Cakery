using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

namespace _GAME.Scripts.Level.LevelStrawberryCake
{
    public class ButtonOpenGrillerClickObj : ClickOb
    {
        [SerializeField] private SpriteRenderer open;
        [SerializeField] private SpriteRenderer close;
        protected override void OnMouseDown()
        {
            AudioManager.Instance.PlaySFX(AudioClipId.ClickObj);
            close.gameObject.SetActive(true);

            close.DOFade(1,0.25f).OnComplete(() =>
            {
                isCompleted = true;
            });
            open.DOFade(0,0.15f).OnComplete(() =>
            {
                open.transform.rotation = Quaternion.Euler(0f,0f,0f);
                open.gameObject.SetActive(false);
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