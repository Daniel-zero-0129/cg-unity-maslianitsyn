using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AudioSource))]
public class NightAmbientAudio : MonoBehaviour
{
    [SerializeField] private float volume = 0.22f;
    [SerializeField] private int loopDurationSeconds = 8;

    private AudioSource _source;
    private bool _isMuted;

    private void Awake()
    {
        _source = GetComponent<AudioSource>();
        _source.loop = true;
        _source.playOnAwake = false;
        _source.spatialBlend = 0f;
        _source.volume = volume;
        _source.clip = GenerateNocturnalLoop(loopDurationSeconds, 22050);
    }

    private void Start()
    {
        _source.Play();
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard != null && keyboard.mKey.wasPressedThisFrame)
        {
            _isMuted = !_isMuted;
            _source.mute = _isMuted;
        }

        var mouse = Mouse.current;
        if (!_isMuted && !_source.isPlaying && mouse != null && mouse.leftButton.wasPressedThisFrame)
        {
            _source.Play();
        }
    }

    private AudioClip GenerateNocturnalLoop(int durationSec, int sampleRate)
    {
        int sampleCount = durationSec * sampleRate;
        float[] data = new float[sampleCount];
        float twoPi = Mathf.PI * 2f;

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;

            float breath1 = 0.65f + 0.35f * Mathf.Sin(twoPi * 0.125f * t);
            float breath2 = 0.60f + 0.40f * Mathf.Cos(twoPi * 0.25f * t);

            float pad =
                0.35f * Mathf.Sin(twoPi * 110f * t) * breath1 +
                0.24f * Mathf.Sin(twoPi * 165f * t) * breath2 +
                0.18f * Mathf.Sin(twoPi * 220f * t) * breath1 +
                0.10f * Mathf.Sin(twoPi * 247f * t) * breath2 +
                0.08f * Mathf.Sin(twoPi * 330f * t) * breath1;

            float chime = 0f;
            if (t >= 1.5f && t < 4.5f)
            {
                float dt = t - 1.5f;
                chime += Mathf.Sin(twoPi * 660f * dt) * Mathf.Exp(-dt * 2.2f) * 0.14f;
            }
            if (t >= 5.2f && t < 7.8f)
            {
                float dt = t - 5.2f;
                chime += Mathf.Sin(twoPi * 880f * dt) * Mathf.Exp(-dt * 2.6f) * 0.10f;
            }

            data[i] = Mathf.Clamp((pad + chime) * 0.55f, -0.95f, 0.95f);
        }

        AudioClip clip = AudioClip.Create("NightClearingAmbient", sampleCount, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}