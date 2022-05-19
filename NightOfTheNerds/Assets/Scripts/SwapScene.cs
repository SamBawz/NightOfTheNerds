using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SwapScene : MonoBehaviour
{
    public void Swap(int sceneNumber)
    {
        Loader.Load((Loader.Scene)sceneNumber);
    }
}
