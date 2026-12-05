using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class PlayAudio : MonoBehaviour
{
    public AudioSource clip;
    public void TocarSom(int index)
    {
        clip.Play();
        
    }
}
