using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Loader
{
    public enum Scene
    {
        IntroScene,
        CottonScene,
        EndScene
    }

    public static void Load(Scene scene)
    {
        Audio.resetAudio();
        Quests.clearQuestLog();
        SceneManager.LoadScene(scene.ToString());
    }
}
