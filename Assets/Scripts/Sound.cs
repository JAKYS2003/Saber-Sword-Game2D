using UnityEngine;
using UnityEngine.Audio;

public class Sound : MonoBehaviour
{
  public AudioSource jumpAudioSource;
  public void PlayJumpSound()
    {
        jumpAudioSource.Play();
    }
  public AudioSource playerAttackSource;
    public void PlayerAttackSound()
    {
        playerAttackSource.Play();
    }
  public AudioSource playerHurtSource;
    public void PlayerHurtSound()
    {
        playerHurtSource.Play();
    }
    public AudioSource playerDashSource;
    public void PlayerDashSound()
    {
        playerDashSource.Play();
    }
    public AudioSource EnemiesDieSource;
    public void EnemiesDieSound()
    {
        EnemiesDieSource.Play();
    }
    public AudioSource PlayerQAttckSource;
    public void PlayerQAttckSound()
    {
        PlayerQAttckSource.Play();
    }
}


