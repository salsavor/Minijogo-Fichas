using UnityEngine;

public class Music : MonoBehaviour
{

    public static GameObject music;

    void Start()
    {
        BackgroundMusic();
    }
    void BackgroundMusic()
    {
        DontDestroyOnLoad(gameObject);
        if (music == null)
        {
            music = gameObject;
        }
        else
        {
            Destroy(gameObject);
        }

    }

}
