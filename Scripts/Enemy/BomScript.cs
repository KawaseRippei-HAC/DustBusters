using UnityEngine;

public class ExplosionSound : MonoBehaviour
{
    public static void Play(AudioClip clip, Vector3 position, float volume = 1f)
    {
        if (clip == null) return;

        GameObject soundObject = new GameObject("ExplosionSound");

        soundObject.transform.position = position;

        AudioSource source = soundObject.AddComponent<AudioSource>();

        source.clip = clip;
        source.volume = volume;
        source.spatialBlend = 0f; // 2Dâπê∫
        source.Play();

        Destroy(soundObject, clip.length);
    }
}