using UnityEngine;

public class BgMusicCon : MonoBehaviour
{
    private static BgMusicCon instance;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
