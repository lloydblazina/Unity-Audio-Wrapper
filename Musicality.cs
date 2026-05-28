using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Musicality : MonoBehaviour
{
    public Musicality Instance { get; private set; }

    [SerializeField, Tooltip("The scene's main audio source")]
    private AudioSource audioSource;
    private bool crescendoActive = false;
    private bool fadeActive = false;

    private Vector3 soundPosition;
    private float fadeDistance;

    public enum SoundModifier
    {
        None = 0,
        Crescendo = 1,
        Fade = 2,
        Spatial = 3 // 3d sounds
    }

    // TODO: add sound mixer to apply effects
    public enum SoundFilter
    {
        None = 0,
        Radio = 1,
        UnderWater = 2
    }

    public class MusicError
    {
        private List<string> messages = new List<string>();

        public void AddMessage(string message)
        {
            messages.Add(message);
        }

        public List<string> GetMessages()
        {
            return new List<string>(messages);
        }

        public bool exists()
        {
            return messages.Count > 0;
        }

        public void DisplayMessages()
        {
            foreach (string message in messages)
            {
                Debug.Log(message);
            }
        }
    }

    private MusicError DomainCheck()
    {
        MusicError error = new MusicError();

        if (audioSource == null)
        {
            error.AddMessage("Audio Source does not exist!");
        }

        if (!audioSource.isPlaying)
        {
            error.AddMessage("Attempted to play audio while the main audio source is already occupied!");
        }

        if (error.exists())
        {
            error.DisplayMessages();
        }

        return error;
    }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(Instance);
        }

        Instance = this;
    }

    public void OneShot(AudioClip audioClip, float volume, SoundModifier soundModifier = 0, SoundFilter soundFilter = 0)
    {
        MusicError error = DomainCheck();
        if (error.exists()) return;

        if (soundModifier == 0 && soundFilter == 0)
        {
            audioSource.PlayOneShot(audioClip, volume);
            return;
        }

        // TODO: Modify sound using sound mixer then play audio
    }

    public void Loop(AudioClip audioClip, float volume, SoundModifier soundModifier, SoundFilter soundFilter)
    {
        MusicError error = DomainCheck();
        if (error.exists()) return;

        // TODO: finish loop method

        // Get length of audio file so we can know when to start the sound again
        // Do we want to fade in/out?
    }

    [ContextMenu("Crescendo")]
    public void Crescendo(float duration, float finalVolume)
    {
        MusicError error = DomainCheck();
        if (error.exists()) return;

        if (crescendoActive) return;

        StartCoroutine(CrescendoRoutine(duration, finalVolume));
    }

    private IEnumerator CrescendoRoutine(float duration, float targetVolume)
    {
        crescendoActive = true;
        Mute();

        if (!audioSource.isPlaying) audioSource.Play();

        float currentTime = 0f;
        while (currentTime < duration)
        {
            currentTime += Time.deltaTime;

            // Gradually increase volume
            float volume = Mathf.Lerp(0f, targetVolume, currentTime / duration);
            SetVolume(volume);

            yield return null;
        }

        crescendoActive = false;
    }

    public void Mute() => audioSource.volume = 0f;

    public void SetVolume(float volume) => audioSource.volume = volume;

    public void Stop() => audioSource.Stop();
}
