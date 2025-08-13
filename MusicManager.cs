using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [SerializeField] private AudioSource musicSource;
    public static float musicTime;

    private void Start()
    {
        StartMusicFromMusicTime();
    }

    public void SaveMusicTimeNowAndPause()
    {
        musicTime = musicSource.time;
        musicSource.Pause();
    }

    public void StartMusicFromMusicTime()
    {
        musicSource.time = musicTime;
        musicSource.Play();
    }

    public void setMusicTimeToZero()
    {
        musicTime = 0f;
    }
}
