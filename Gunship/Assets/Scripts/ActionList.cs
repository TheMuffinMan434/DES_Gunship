using UnityEngine;
using System.Collections.Generic;

public class ActionList
{
    private List<Actions> actionList;

    public ActionList()
    {
        actionList = new List<Actions>();
    }

    public void Update(float dt)
    {
        for(int i = 0; i < actionList.Count; ++i)
        {
            bool notDone = actionList[i].Update(dt);
            if (actionList[i].IsBlocking())
            {
                break;
            }
            if(!notDone)
            {
                actionList.RemoveAt(i);
                --i;
            }
        }
    }


    public void AddAction(Actions action)
    {
        actionList.Add(action);
    }
}
