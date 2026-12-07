using Misc;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ControlsPressDisplay : CachedTransformMonoBehaviour
    {
        [SerializeField] private Color m_colorDefault = Color.white;
        [SerializeField] private Color m_colorPressed = Color.cyan;
        [SerializeField] private Image m_image;
        [SerializeField] private Shadow m_shadow;
        
        private Vector2 m_offset;
        private Vector2 m_anchoredPosition;
        private bool m_pressed;

        public bool pressed
        {
            set
            {
                if (m_pressed == value)
                    return;

                m_pressed = value;
                m_image.color = value ? m_colorPressed : m_colorDefault;
                anchoredPosition = value ? m_anchoredPosition + m_offset : m_anchoredPosition;
                m_shadow.enabled = !value;
            }
        }

        protected override void Awake()
        {
            base.Awake();
            float x = m_shadow.effectDistance.x;
            float y = m_shadow.effectDistance.y;
            if (x != 0f)
                m_offset = new Vector2(0f, Mathf.Abs(x) * -1f);
            else if (y != 0f)
                m_offset = new Vector2(0f, Mathf.Abs(y) * -1f);
            m_anchoredPosition = anchoredPosition;
        }
    }
}
