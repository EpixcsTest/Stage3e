using GameLogic;
using UnityEngine;

namespace Misc
{
    public class HandbrakeVFX : MonoBehaviour
    {
        [SerializeField] private ParticleSystem[] m_vfx;
        private bool m_isPlaying;

        private void Awake()
        {
            Stop(true);
        }

        private void Update()
        {
            if (CarControls.handbrake && Mathf.Abs(CarCharacter.currentSpeed) > 1f)
                Play();
            else
                Stop();
        }

        private void Play()
        {
            if (m_isPlaying)
                return;

            foreach (ParticleSystem vfx in m_vfx)
                vfx.Play();

            m_isPlaying = true;
        }

        private void Stop(bool force = false)
        {
            if (!force && !m_isPlaying)
                return;

            foreach (ParticleSystem vfx in m_vfx)
                vfx.Stop();

            m_isPlaying = false;
        }
    }
}