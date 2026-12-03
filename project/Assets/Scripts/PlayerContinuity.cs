using UnityEngine;

public class PlayerContinuity : MonoBehaviour
{
    public static PlayerContinuity instance;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
}
