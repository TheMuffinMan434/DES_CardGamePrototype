using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class ActionList
{
    private List<Action> actionList;
    private bool playList;
    private bool debug;
    private TextMeshProUGUI debugTextBox;

    public ActionList()
    {
        actionList = new List<Action>();
        playList = true;
        debug = false;
        debugTextBox = GameObject.Find("DebugBox").GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    public void UpdateList(float dt)
    {
        if(playList)
        {
            for(int i = 0; i < actionList.Count && i >= 0; i++)
            {
                actionList[i].UpdateTime(dt);
                if (!actionList[i].IsDelaying())
                {
                    bool stillUpdating = actionList[i].UpdateAction();
                    if (stillUpdating && actionList[i].IsBlocking()) { break; }
                    if (!stillUpdating && i < actionList.Count)
                    {
                        actionList.RemoveAt(i);
                        --i;
                    }
                }
            }

            if (debug)
            {
                debugTextBox.text = "Debug Log:\n";
                foreach(Action action in actionList)
                {
                    debugTextBox.text += action.GetName() + " " + action.GetDuration() + " " + action.GetInfo() + (action.IsBlocking()? " B": "") + "\n";
                }
            }
        }
    }

    public void ToggleDebug()
    {
        debug = !debug;
        if(!debug)
        {
            debugTextBox.text = string.Empty;
        }
    }

    public void PauseList()
    {
        if (debug)
        { 
            debugTextBox.text = "List Paused";
        }
        playList = false;
    }
    
    public void PlayList()
    {
        if (debug)
        {
            debugTextBox.text = "Resume List";
        }
        playList = true;
    }

    public void NukeTheList()
    {
        if(debug)
        {
            debugTextBox.text = "Clearing the List";
        }
        actionList.Clear();
    }

    public bool Empty()
    {
        return actionList.Count == 0;
    }

    public int Size() { return actionList.Count; }

    public void AddAction(Action action)
    {
        actionList.Add(action);
    }

    public void MoveTo(float delayTime, float activeTime, Vector3 startPosition, Vector3 endPosition, GameObject entity, Action.Ease easeType = Action.Ease.Linear, bool blocking = false)
    {
        actionList.Add(new MoveAction(delayTime, activeTime, startPosition, endPosition, entity, easeType, blocking));
    }

    public void MoveTo(float delayTime, float activeTime, Vector3 endPosition, GameObject entity, Action.Ease easeType = Action.Ease.Linear, bool blocking = false)
    {
        actionList.Add(new MoveAction(delayTime, activeTime, endPosition, entity, easeType, blocking));
    }

    public void RotateTo(float delayTime, float activeTime, Quaternion startRotation, Quaternion endRotation, GameObject entity, Action.Ease easeType = Action.Ease.Linear,  bool blocking = false)
    {
        actionList.Add(new RotateAction(delayTime, activeTime, startRotation, endRotation, entity, easeType, blocking));
    }

    public void RotateTo(float delayTime, float activeTime, Quaternion endRotation, GameObject entity, Action.Ease easeType = Action.Ease.Linear, bool blocking = false)
    {
        actionList.Add(new RotateAction(delayTime, activeTime, endRotation, entity, easeType, blocking));
    }

    public void Flip(float delayTime, float activeTime, GameObject entity, Action.Ease easeType = Action.Ease.Linear, bool blocking = false)
    {
        actionList.Add(new RotateAction(delayTime, activeTime, entity.transform.rotation, Quaternion.Euler(entity.transform.rotation.eulerAngles + new Vector3(0.0f, 180.0f, 0.0f)), entity, easeType, blocking));
    }

    public void ScaleTo(float delayTime, float activeTime, Vector3 startScale, Vector3 endScale, GameObject entity, Action.Ease easeType = Action.Ease.Linear, bool blocking = false)
    {
        actionList.Add(new ScaleAction(delayTime, activeTime, startScale, endScale, entity, easeType, blocking));
    }

    public void ScaleTo(float delayTime, float activeTime, Vector3 endScale, GameObject entity, Action.Ease easeType = Action.Ease.Linear, bool blocking = false)
    {
        actionList.Add(new ScaleAction(delayTime, activeTime, endScale, entity, easeType, blocking));
    }

    public void FadeComponentsIn(float delayTime, float activeTime, GameObject entity, Action.Ease easeType = Action.Ease.Linear, bool blocking = false)
    {
        actionList.Add(new FadeComponentsAction(delayTime, activeTime, 1.0f, entity, easeType, blocking));
    }

    public void FadeComponentsOut(float delayTime, float activeTime, GameObject entity, Action.Ease easeType = Action.Ease.Linear, bool blocking = false)
    {
        actionList.Add(new FadeComponentsAction(delayTime, activeTime, 0.0f, entity, easeType, blocking));
    }

    public void Callback(float delayTime, System.Action func, bool blocking = false)
    {
        actionList.Add(new CallbackAction(delayTime, func, blocking));
    }

    public void CallbackEntity(float delayTime, System.Action<GameObject> func, GameObject entity, bool blocking = false)
    {
        actionList.Add(new CallbackActionParam<GameObject>(delayTime, func, entity, blocking));
    }
}
