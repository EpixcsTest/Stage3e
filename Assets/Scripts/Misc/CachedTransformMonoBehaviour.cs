using UnityEngine;

namespace Misc
{
    public class CachedTransformMonoBehaviour : MonoBehaviour
    {
        private Transform m_cachedTransform;

        public Vector3 position
        {
            get => m_cachedTransform.position;
            set => m_cachedTransform.position = value;
        }

        public Vector2 anchoredPosition
        {
            get => (m_cachedTransform as RectTransform)?.anchoredPosition ?? Vector2.zero;
            set
            {
                if (m_cachedTransform is RectTransform rectTransform)
                    rectTransform.anchoredPosition = value;
            }
        }

        public Vector3 eulerAngles
        {
            get => m_cachedTransform.rotation.eulerAngles;
            set => m_cachedTransform.eulerAngles = value;
        }

        public Vector3 localEulerAngles
        {
            get => m_cachedTransform.localEulerAngles;
            set => m_cachedTransform.localEulerAngles = value;
        }

        public Quaternion rotation
        {
            get => m_cachedTransform.rotation;
            set => m_cachedTransform.rotation = value;
        }

        public Vector3 forward => m_cachedTransform.forward;
    
        protected virtual void Awake()
        {
            m_cachedTransform = transform;
        }
    }
}
