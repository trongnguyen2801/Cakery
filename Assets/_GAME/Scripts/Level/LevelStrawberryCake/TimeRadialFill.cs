using System.Collections;
using UnityEngine;

namespace _GAME.Scripts.Level.LevelStrawberryCake
{
    public class TimeRadialFill : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private bool reverseDirection = false;
        
        [Header("Auto Fill (Optional)")]
        [SerializeField] private bool useAutoFill = false;
        [Range(0, 1)] [SerializeField] private float targetFill = 1f;
        [SerializeField] private float duration = 3f;
        
        private Material materialInstance;
        private Coroutine fillRoutine;
        private const string FILL_AMOUNT_PROPERTY = "_FillAmount";

        private void Awake()
        {
            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();
            
            if (spriteRenderer != null && spriteRenderer.material != null)
            {
                materialInstance = spriteRenderer.material;
            }
        }

        private void OnEnable()
        {
            ResetFill();
        }

        public void SetFillAmount(float progress)
        {
            if (materialInstance == null) return;
            
            progress = Mathf.Clamp01(progress);
            
            float fillValue = reverseDirection ? (1f - progress) : progress;
            
            materialInstance.SetFloat(FILL_AMOUNT_PROPERTY, fillValue);
        }
        public void ResetFill()
        {
            if (materialInstance == null) return;
            
            float initialValue = reverseDirection ? 1f : 0f;
            materialInstance.SetFloat(FILL_AMOUNT_PROPERTY, initialValue);
        }
        public void StartAutoFill()
        {
            if (!useAutoFill) return;
            
            if (fillRoutine != null)
                StopCoroutine(fillRoutine);
            
            fillRoutine = StartCoroutine(FillRoutine(targetFill, duration));
        }
        private IEnumerator FillRoutine(float target, float time)
        {
            if (materialInstance == null) yield break;
            
            float start = materialInstance.GetFloat(FILL_AMOUNT_PROPERTY);
            float elapsed = 0f;

            while (elapsed < time)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / time);
                float currentFill = Mathf.Lerp(start, target, t);
                materialInstance.SetFloat(FILL_AMOUNT_PROPERTY, currentFill);
                yield return null;
            }
            
            materialInstance.SetFloat(FILL_AMOUNT_PROPERTY, target);
        }

        private void OnDestroy()
        {
            if (materialInstance != null)
            {
                Destroy(materialInstance);
            }
        }
    }
}