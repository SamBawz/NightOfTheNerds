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
        SampleScene
    }

    public static void Load(Scene scene)
    {
        Quests.clearQuestLog();
        SceneManager.LoadScene(scene.ToString());
    }
}
