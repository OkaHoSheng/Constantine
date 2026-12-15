using UnityEngine;
using System.Collections;

public class PlayRandomSFX : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip[] clips;  

    void Start()
    {
        StartCoroutine(PlayLoop());
    }

    IEnumerator PlayLoop()
    {
        while (true)
        {
            AudioClip clip = clips[Random.Range(0, clips.Length)];
            audioSource.PlayOneShot(clip);

            yield return new WaitForSeconds(10f);
        }
    }
}
