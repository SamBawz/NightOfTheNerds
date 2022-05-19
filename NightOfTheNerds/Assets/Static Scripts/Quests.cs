using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Quests
{
    //All quests are made here
    /*
    public static Quest quest_cotton_1 = new Quest(1, "Praat met oma");
    public static Quest quest_cotton_2 = new Quest(2, "Vul de gieter met water");
    public static Quest quest_cotton_3 = new Quest(3, "Vul de water met gieter");
    */

    public static int questsCompleted = 0;
    public class Quest
    {
        public string description;
        public bool activated;
        public bool _completed;

        public bool completed
        {
            get { return _completed; }
            set
            {
                _completed = value;

                //Count how many quests are completed
                int numberCompleted = 0;
                foreach (Quest quest in quests)
                {
                    if (quest.completed == true)
                    {
                        numberCompleted++;
                    }
                }
                questsCompleted = numberCompleted;
            }
        }

        //Constructor
        public Quest(string QuestDescription, bool QuestActivated)
        {
            description = QuestDescription;
            activated = QuestActivated;
            completed = false;

            //Add new quest to the quest list
            quests.Add(this);

            //Write the description in the ui..

        }
    }

    //All quests get automatically added to this list.
    public static List<Quest> quests = new List<Quest>();

    public static void clearQuestLog()
    {
        questsCompleted = 0;
        /*
        foreach (Quest quest in quests)
        {
            quest.activated = false;
            quest.completed = false;
        }
        */

        List<Quest> quests = new List<Quest>();
    }
}