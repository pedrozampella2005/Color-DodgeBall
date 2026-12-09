using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public sealed class CourtAudio : MonoBehaviour
{
    private static CourtAudio active;
    private AudioSource source;
    private AudioClip throwCue;
    private AudioClip hitCue;
    private AudioClip missCue;

    public static void Attach(GameObject player)
    {
        if (!player.TryGetComponent<CourtAudio>(out _))
            player.AddComponent<CourtAudio>();
    }

    private void Awake()
    {
        active = this;
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;

        throwCue = MakeChirp("Lanzamiento", 520f, 260f, 0.065f);
        hitCue = MakeChirp("Acierto", 490f, 890f, 0.14f);
        missCue = MakeChirp("Otro color", 210f, 125f, 0.085f);
    }

    public static void Throw()
    {
        if (active) active.source.PlayOneShot(active.throwCue, 0.10f);
    }

    public static void Hit()
    {
        if (active) active.source.PlayOneShot(active.hitCue, 0.18f);
    }

    public static void Miss()
    {
        if (active) active.source.PlayOneShot(active.missCue, 0.13f);
    }

    private static AudioClip MakeChirp(string label, float startHz, float endHz, float duration)
    {
        const int sampleRate = 22050;
        var samples = new float[Mathf.CeilToInt(duration * sampleRate)];
        float phase = 0f;
        for (int i = 0; i < samples.Length; i++)
        {
            float progress = i / (float)(samples.Length - 1);
            float attack = Mathf.Clamp01(i / (sampleRate * 0.005f));
            float decay = (1f - progress) * (1f - progress);
            samples[i] = Mathf.Sin(phase) * attack * decay;
            phase += 2f * Mathf.PI * Mathf.Lerp(startHz, endHz, progress) / sampleRate;
        }

        var clip = AudioClip.Create(label, samples.Length, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private void OnDestroy()
    {
        if (active == this) active = null;
        Destroy(throwCue);
        Destroy(hitCue);
        Destroy(missCue);
    }
}
