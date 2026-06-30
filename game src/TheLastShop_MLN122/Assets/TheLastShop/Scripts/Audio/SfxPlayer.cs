using UnityEngine;

namespace TheLastShop.Audio
{
    public static class SfxPlayer
    {
        private static AudioSource audioSource;

        public static void Play(AudioClip clip, float volume = 1f)
        {
            if (clip == null)
            {
                return;
            }

            EnsureAudioSource();
            audioSource.PlayOneShot(clip, Mathf.Clamp01(volume));
        }

        private static void EnsureAudioSource()
        {
            if (audioSource != null)
            {
                return;
            }

            GameObject audioObject = new GameObject("SfxPlayer");
            Object.DontDestroyOnLoad(audioObject);

            audioSource = audioObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.loop = false;
        }
    }
}
