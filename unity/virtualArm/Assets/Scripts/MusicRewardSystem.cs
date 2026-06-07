using UnityEngine;

public class MusicRewardSystem : MonoBehaviour
{
    public AudioSource musicSource;


    float targetVolume = 0f;
    public void CorrectAnswerMusic()
    {
        if (musicSource != null) {
            targetVolume = 1f;
            musicSource.UnPause();
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = Camera.main.transform.position;
        musicSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        targetVolume -= 1f / 10f * Time.deltaTime;
        targetVolume = Mathf.Clamp01(targetVolume);
        musicSource.volume = targetVolume;
        if (targetVolume == 0f)
        {
            musicSource.Pause();
        }

    }
}
