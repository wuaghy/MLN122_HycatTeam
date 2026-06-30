using System.Collections;
using UnityEngine;

namespace TheLastShop.Audio
{
    public static class BgmPlayer
    {
        private static AudioSource audioSource;
        private static BgmRunner runner;
        private static AudioClip currentClip;
        private static bool isPaused;

        public static void Play(AudioClip clip, float startTime = 0f, float volume = 1f, bool loop = true)
        {
            if (clip == null)
            {
                return;
            }

            EnsureAudioSource();

            if (currentClip == clip)
            {
                audioSource.volume = Mathf.Clamp01(volume);
                audioSource.loop = loop;

                if (isPaused)
                {
                    audioSource.UnPause();
                    isPaused = false;
                }

                if (!audioSource.isPlaying)
                {
                    audioSource.Play();
                }

                return;
            }

            runner.StopAllCoroutines();
            audioSource.Stop();
            audioSource.clip = clip;
            audioSource.volume = Mathf.Clamp01(volume);
            audioSource.loop = loop;
            currentClip = clip;
            isPaused = false;
            runner.StartCoroutine(PlayFromTimeRoutine(Mathf.Max(0f, startTime)));
        }

        public static void Pause()
        {
            if (audioSource == null || !audioSource.isPlaying)
            {
                return;
            }

            audioSource.Pause();
            isPaused = true;
        }

        public static void Resume()
        {
            if (audioSource == null || !isPaused)
            {
                return;
            }

            audioSource.UnPause();
            isPaused = false;
        }

        public static void Stop()
        {
            if (audioSource == null)
            {
                return;
            }

            if (runner != null)
            {
                runner.StopAllCoroutines();
            }

            audioSource.Stop();
            audioSource.clip = null;
            currentClip = null;
            isPaused = false;
        }

        private static IEnumerator PlayFromTimeRoutine(float startTime)
        {
            if (audioSource.clip.loadState == AudioDataLoadState.Unloaded)
            {
                audioSource.clip.LoadAudioData();
            }

            while (audioSource.clip != null &&
                   audioSource.clip.loadState != AudioDataLoadState.Loaded &&
                   audioSource.clip.loadState != AudioDataLoadState.Failed)
            {
                yield return null;
            }

            if (audioSource.clip == null)
            {
                yield break;
            }

            if (audioSource.clip.loadState == AudioDataLoadState.Loaded)
            {
                audioSource.time = Mathf.Min(startTime, Mathf.Max(0f, audioSource.clip.length - 0.01f));
                audioSource.Play();
            }
        }

        private static void EnsureAudioSource()
        {
            if (audioSource != null && runner != null)
            {
                return;
            }

            GameObject audioObject = new GameObject("BgmPlayer");
            Object.DontDestroyOnLoad(audioObject);

            runner = audioObject.AddComponent<BgmRunner>();
            audioSource = audioObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.loop = true;
            audioSource.spatialBlend = 0f;
            audioSource.ignoreListenerPause = true;
        }

        private sealed class BgmRunner : MonoBehaviour
        {
        }
    }
}
