using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Quests
{
    public static int questsCompleted = 0;

    class Quest
    {
        public string name;
        public string description;
        public bool activated = false;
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
        public Quest(string QuestName, string QuestDescription)
        {
            name = QuestName;
            description = QuestDescription;
            completed = false;

            //Add new quest to the quest list
            quests.Add(this);

            //Write the description in the ui..

        }
    }

    //All quests get automatically added to this list
    static List<Quest> quests = new List<Quest>(5);

    public static void clearQuestLog()
    {
        questsCompleted = 0;
        quests.Clear();

        //Clear the description of the ui
    }
}
