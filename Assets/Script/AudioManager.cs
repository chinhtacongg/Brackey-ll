using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource effectAudio;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip coinSound;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CoinSound()
    {
        effectAudio.PlayOneShot(coinSound);
    }

    public void JumpSound()
    {
        effectAudio.PlayOneShot(jumpSound);
    }
}
