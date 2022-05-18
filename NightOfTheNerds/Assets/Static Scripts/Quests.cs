using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Quests
{
    public enum Scene
    {
        IntroScene,
        CottonScene
    }

    //All quests are made here
    public static Quest quest_cotton_1 = new Quest(Scene.CottonScene, "Praat met oma");
    public static Quest quest_cotton_2 = new Quest(Scene.CottonScene, "Vul de gieter met water");
    public static Quest quest_cotton_3 = new Quest(Scene.CottonScene, "Vul de water met gieter");

    public static int questsCompleted = 0;
    public static int questId = 1;
    public class Quest
    {
        public int id;
        public Scene scene;
        public string description;
        public bool activated;
        public bool _completed;
        public bool completed {
            get { return _completed; } 
            set { 
                _completed = value;

                //Count how many quests are completed
                int completed = 0;
                foreach (Quest quest in quests)
                {
                    if (quest.completed == true)
                    {
                        completed++;
                    }
                }
                questsCompleted = completed;
            }  
        }

        //Constructor
        public Quest(Scene QuestScene, string QuestDescription)
        {
            id = questId;
            questId++;
            scene = QuestScene;
            description = QuestDescription;
            completed = false;
            activated = false;

            //Add new quest to the quest list
            quests.Add(this);

            //Write the description in the ui..

        }
    }

    //All quests get automatically added to this list
    public static List<Quest> quests = new List<Quest>(5);

    public static void clearQuestLog()
    {
        foreach(Quest quest in quests)
        {
            quest.activated = false;
            quest.completed = false;
        }
        questsCompleted = 0;

        //Clear the description of the ui
    }
}
