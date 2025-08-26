using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;


public class AudioPlayer : MonoBehaviour
{
    [Header("Shooting")]
    [SerializeField] AudioClip shootingClip;
    [SerializeField][Range(0f, 1f)] float shootingVolume = 1f;
    [Header("Dameging")]
    [SerializeField] AudioClip damegingClip;
    [SerializeField][Range(0f, 1f)] float damegingVolume = 1f;

    static AudioPlayer instance;

    void Awake()
    {
        ManageSingleton();
    }
    void ManageSingleton()
    {
        
        if(instance != null )
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }


    public void PlayShootingClip()
    {
        PlayClip(shootingClip, shootingVolume);
    }

    public void PlayDamegingClip()
    {
        PlayClip(damegingClip, damegingVolume);
    }

    void PlayClip(AudioClip clip, float volume)
    {
        if (clip != null)
        {
            Vector3 cameraPos = Camera.main.transform.position;
            AudioSource.PlayClipAtPoint(clip, cameraPos, volume);
        }

    }


}
