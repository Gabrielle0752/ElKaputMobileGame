using UnityEngine;
using UnityEngine.Video;

public class LanceVideo1 : MonoBehaviour
{
    public VideoPlayer video;
    public GameObject ecran;        // EcranVideo (Raw Image)
    public GameObject spriteFixe;   // LevierFixe (Image)

    void Start()
    {
        video.playOnAwake = false;
        video.isLooping = false;
        video.loopPointReached += Fin;
        ecran.SetActive(false);
        spriteFixe.SetActive(true);
    }

    public void Lancer()
    {
        if (video.isPlaying) return; // évite de relancer pendant l'animation
        video.Stop();
        video.time = 0;
        video.prepareCompleted += Pret;
        video.Prepare();
    }

    void Pret(VideoPlayer v)
    {
        v.prepareCompleted -= Pret;
        spriteFixe.SetActive(false);
        ecran.SetActive(true);
        v.Play();
    }

    void Fin(VideoPlayer v)
    {
        v.Stop();
        ecran.SetActive(false);
        spriteFixe.SetActive(true);
    }
}