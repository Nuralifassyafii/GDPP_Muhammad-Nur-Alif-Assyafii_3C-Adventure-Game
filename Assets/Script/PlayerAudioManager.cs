using UnityEngine;

public class PlayerAudioManager : MonoBehaviour
{
    public AudioSource footStep;
    public AudioSource landing;
    public AudioSource punching;
    public AudioSource gliding;
    
    public void PlayFootStep()
    {
        footStep.Play();
    }
    public void PlayLanding()
    {
        landing.Play();
    }
    public void PlayPunching()
    {
        punching.Play();
    }
    public void PlayGliding()
    {
        gliding.Play();
    }
    public void StopPlayGliding()
    {
        gliding.Stop();
    }

}
