using Unity.VisualScripting;
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class Action
{
    public enum Ease
    {
        Linear,
        Ease_In,
        Ease_Out,
        Ease_In_Ease_Out,
        Bounce
    }

    public string name;
    public float delay;
    public float duration;
    public float currentTime;
    public GameObject entity;
    public Ease easeType;
    public bool blocking;
    public float deltaTime;

    public float percentDone = 0.0f;

    public Action(string name, float delayTime, float activeTime, GameObject entity, Ease easeType = Ease.Linear, bool blocking = false)
    {
        this.name = name;
        this.delay = delayTime;
        this.duration = activeTime;
        this.currentTime = 0.0f;
        this.entity = entity;
        this.easeType = easeType;
        this.blocking = blocking;
        this.deltaTime = 0.0f;
    }

    public void UpdateTime(float dt)
    {
        deltaTime = dt;
        if(delay > 0.0f)
        {
            delay -= dt;
            if(delay < 0.0f)
            {
                delay = 0.0f;
            }
        }
        else
        {
            currentTime += dt;
            if(currentTime > duration)
            {
                currentTime = duration;
            }
            percentDone = CalculateEase(currentTime / ((duration == 0.0f)? 1.0f : duration));
        }
    }

    public virtual bool UpdateAction()
    {
        if (entity == null || entity.IsDestroyed())
        {
            return false;
        }
        return true;
    }

    private float CalculateEase(float currentPercent)
    {
        switch(this.easeType)
        {
            case Ease.Linear:
                return currentPercent;
            case Ease.Ease_In:
                return Mathf.Pow(currentPercent, 4.0f);
            case Ease.Ease_Out:
                return Mathf.Pow(currentPercent, 0.25f);
            case Ease.Ease_In_Ease_Out:
                return currentPercent;
            case Ease.Bounce:
                return currentPercent;
            default:
                return currentPercent;
        }
    }


    public bool IsBlocking() { return blocking; }

    public bool IsDelaying() { return delay > 0.0f; }

    public void SetDelay(float newDelay) { delay = newDelay; }
    public void SetDuration(float newDuration) { duration = newDuration; }

    public string GetName() { return name; }
    public float GetDuration()
    {
        if (delay > 0.0f) { return -1 * delay; }
        return duration - currentTime;
    }

    public virtual string GetInfo()
    {
        return string.Empty;
    }
}

public class WaitAction : Action
{
    public WaitAction(float delayTime, float activeTime) : base("Wait", delayTime, activeTime, null, Ease.Linear, true) {}

    public override bool UpdateAction()
    {
        if(percentDone >= 1.0f)
        {
            return false;
        }
        return true;
    }
}

public class MoveAction : Action
{
    private bool startSet;
    private Vector3 startPosition;
    private Vector3 endPosition;

    public MoveAction(float delayTime, float activeTime, Vector3 startPosition, Vector3 endPosition, GameObject entity, Ease easeType = Ease.Linear, bool blocking = false) : base("Move", delayTime, activeTime, entity, easeType, blocking)
    {
        this.startPosition = startPosition;
        this.endPosition = endPosition;
        this.startSet = true;
    }

    public MoveAction(float delayTime, float activeTime, Vector3 endPosition, GameObject entity, Ease easeType = Ease.Linear, bool blocking = false) : base("Move", delayTime, activeTime, entity, easeType, blocking)
    {
        this.endPosition = endPosition;
        this.startSet = false;
    }

    public override bool UpdateAction()
    {
        if(!base.UpdateAction()) { return false; }
        if (!startSet)
        {
            startPosition = entity.transform.position;
            startSet = true;
        }
        entity.transform.position = startPosition + (endPosition - startPosition) * percentDone;
        if(percentDone == 1) { return false; }
        return true;
    }

    public override string GetInfo()
    {
        if (entity.IsDestroyed()) { return string.Empty; }
        return entity.name + " C: (" + entity.transform.position + ") E: (" + endPosition + ")";
    }
}

public class RotateAction : Action
{
    private Quaternion startRotation;
    private Quaternion endRotation;
    private bool startSet;

    public RotateAction(float delayTime, float activeTime, Quaternion startRotation, Quaternion endRotation, GameObject entity, Ease easeType = Ease.Linear, bool blocking = false) : base("Rotate", delayTime, activeTime, entity, easeType, blocking)
    {
        this.startRotation = startRotation;
        this.endRotation = endRotation;
        this.startSet = true;
    }

    public RotateAction(float delayTime, float activeTime, Quaternion endRotation, GameObject entity, Ease easeType = Ease.Linear, bool blocking = false) : base("Rotate", delayTime, activeTime, entity, easeType, blocking)
    {
        this.endRotation = endRotation;
        this.startSet = false;
    }

    public override bool UpdateAction()
    {
        if (!base.UpdateAction()) { return false; }
        if(!startSet)
        {
            startRotation = entity.transform.rotation;
            startSet = true;
        }
        entity.transform.rotation = Quaternion.Lerp(startRotation, endRotation, percentDone);
        if (percentDone == 1) { return false; }
        return true;
    }

    public override string GetInfo()
    {
        if (entity.IsDestroyed()) { return string.Empty; }
        return entity.name + " C: (" + entity.transform.rotation + ") E: (" + endRotation + ")";
    }
}

public class ScaleAction : Action
{
    private Vector3 startScale;
    private Vector3 endScale;
    private bool startSet;

    public ScaleAction(float delayTime, float actionTime, Vector3 startScale, Vector3 endScale, GameObject entity, Ease easeType = Ease.Linear, bool blocking = false) : base("Scale", delayTime, actionTime, entity, easeType, blocking)
    {
        this.startScale = startScale;
        this.endScale = endScale;
        this.startSet = true;
    }

    public ScaleAction(float delayTime, float actionTime, Vector3 endScale, GameObject entity, Ease easeType = Ease.Linear, bool blocking = false) : base("Scale", delayTime, actionTime, entity, easeType, blocking)
    {
        this.endScale = endScale;
        this.startSet = false;
    }

    public override bool UpdateAction()
    {
        if (!base.UpdateAction()) { return false; }
        if (!startSet)
        {
            startScale = entity.transform.localScale;
            startSet = true;
        }
        entity.transform.localScale = startScale + ((endScale - startScale) * percentDone);
        if (percentDone == 1) { return false; }
        return true;
    }

    public override string GetInfo()
    {
        if(entity.IsDestroyed()) { return string.Empty; }
        return entity.name + " C: (" + entity.transform.localScale + ") E: (" + endScale + ")";
    }
}

public class FadeComponentsAction : Action
{
    private float endAlpha;
    SpriteRenderer[] sprites;
    List<float> spriteStartAlphas = new List<float>();
    TextMeshProUGUI[] texts;
    List<float> textStartAlphas = new List<float>();
    private bool startSet;

    public FadeComponentsAction(float delayTime, float actionTime, float startAlpha, float endAlpha, GameObject entity, Ease easeType = Ease.Linear, bool blocking = false) : base("Fade", delayTime, actionTime, entity, easeType, blocking)
    {
        //Any sprites attached to the object
        sprites = entity.GetComponentsInChildren<SpriteRenderer>();
        for(int i = 0; i < sprites.Length; ++i)
        {
            spriteStartAlphas.Add(startAlpha);
        }
        //Any text attached to the object
        texts = entity.GetComponentsInChildren<TextMeshProUGUI>();
        for(int i = 0; i < texts.Length; ++i)
        {
            textStartAlphas.Add(startAlpha);
        }

        this.endAlpha = endAlpha;
        this.startSet = true;
    }

    public FadeComponentsAction(float delayTime, float actionTime, float endAlpha, GameObject entity, Ease easeType = Ease.Linear, bool blocking = false) : base("Fade", delayTime, actionTime, entity, easeType, blocking)
    {
        sprites = entity.GetComponentsInChildren<SpriteRenderer>();
        texts = entity.GetComponentsInChildren<TextMeshProUGUI>();
        this.endAlpha = endAlpha;
        this.startSet = false;
    }

    public override bool UpdateAction()
    {
        if (!base.UpdateAction()) { return false; }
        if (!startSet)
        {
            for (int i = 0; i < sprites.Length; ++i)
            {
                spriteStartAlphas.Add(sprites[i].color.a);
            }
            for (int i = 0; i < texts.Length; ++i)
            {
                textStartAlphas.Add(texts[i].color.a);
            }
            startSet = true;
        }

        for (int i = 0; i < sprites.Length; ++i)
        {
            sprites[i].color = new Color(sprites[i].color.r,  sprites[i].color.g, sprites[i].color.b, spriteStartAlphas[i] + ((endAlpha - spriteStartAlphas[i]) * percentDone));
        }
        for (int i = 0; i < texts.Length; ++i)
        {
            texts[i].color = new Color(texts[i].color.r, texts[i].color.g, texts[i].color.b, textStartAlphas[i] + ((endAlpha - textStartAlphas[i]) * percentDone));
        }
        if (percentDone == 1) { return false; }
        return true;
    }

    public override string GetInfo()
    {
        if (entity.IsDestroyed()) { return string.Empty; }
        return entity.name + " E: (" + endAlpha + ")";
    }
}

public class CallbackAction : Action
{
    System.Action callback;

    public CallbackAction(float delayTime, System.Action callback, bool blocking = false) : base("Callback", delayTime, 0.0f, null, Ease.Linear, blocking)
    {
        this.callback = callback;
    }

    public override bool UpdateAction()
    {
        callback();
        return false;
    }

    public override string GetInfo()
    {
        return callback.ToSafeString();
    }
}

public class CallbackActionUntil : Action
{
    System.Func<bool> callback;
    public CallbackActionUntil(float delayTime, System.Func<bool> callback, bool blocking = false) : base("Callback", delayTime, 0.0f, null, Ease.Linear, blocking)
    {
        this.callback = callback;
    }

    public override bool UpdateAction()
    {
        return callback();
    }

    public override string GetInfo()
    {
        return callback.ToSafeString();
    }
}

public class CallbackActionEntity : Action
{
    System.Action<GameObject> callback;

    public CallbackActionEntity(float delayTime, System.Action<GameObject> callback, GameObject entity, bool blocking = false) : base("Callback", delayTime, 0.0f, entity, Ease.Linear, blocking)
    {
        this.callback = callback;
    }

    public override bool UpdateAction()
    {
        callback(entity);
        return false;
    }

    public override string GetInfo()
    {
        return callback.ToSafeString();
    }
}

public class CallbackActionParam<T> : Action
{
    System.Action<T> callback;
    private T param;

    public CallbackActionParam(float delayTime, System.Action<T> callback, T param, bool blocking = false) : base("Callback", delayTime, 0.0f, null, Ease.Linear, blocking)
    {
        this.callback = callback;
        this.param = param;
    }

    public override bool UpdateAction()
    {
        callback(param);
        return false;
    }

    public override string GetInfo()
    {
        return callback.ToSafeString();
    }
}

public class CallbackActionParam<T, U> : Action
{
    System.Action<T, U> callback;
    private T param_one;
    private U param_two;

    public CallbackActionParam(float delayTime, System.Action<T, U> callback, T param_one, U param_two, bool blocking = false) : base("Callback", delayTime, 0.0f, null, Ease.Linear, blocking)
    {
        this.callback = callback;
        this.param_one = param_one;
        this.param_two = param_two;
    }

    public override bool UpdateAction()
    {
        callback(param_one, param_two);
        return false;
    }

    public override string GetInfo()
    {
        return callback.ToSafeString();
    }
}

public class CallbackActionParam<T, U, V> : Action
{
    System.Action<T, U, V> callback;
    private T param_one;
    private U param_two;
    private V param_three;

    public CallbackActionParam(float delayTime, System.Action<T, U, V> callback, T param_one, U param_two, V param_three, bool blocking = false) : base("Callback", delayTime, 0.0f, null, Ease.Linear, blocking)
    {
        this.callback = callback;
        this.param_one = param_one;
        this.param_two = param_two;
        this.param_three = param_three;
    }

    public override bool UpdateAction()
    {
        callback(param_one, param_two, param_three);
        return false;
    }

    public override string GetInfo()
    {
        return callback.ToSafeString();
    }
}

public class CallbackActionParam<T, U, V, W> : Action
{
    System.Action<T, U, V, W> callback;
    private T param_one;
    private U param_two;
    private V param_three;
    private W param_four;

    public CallbackActionParam(float delayTime, System.Action<T, U, V, W> callback, T param_one, U param_two, V param_three, W param_four, bool blocking = false) : base("Callback", delayTime, 0.0f, null, Ease.Linear, blocking)
    {
        this.callback = callback;
        this.param_one = param_one;
        this.param_two = param_two;
        this.param_three = param_three;
        this.param_four = param_four;
    }

    public override bool UpdateAction()
    {
        callback(param_one, param_two, param_three, param_four);
        return false;
    }

    public override string GetInfo()
    {
        return callback.ToSafeString();
    }
}

public class CallbackActionUntilParam<T> : Action
{
    System.Func<T, bool> callback;
    private T param;

    public CallbackActionUntilParam(float delayTime, System.Func<T, bool> callback, T param, bool blocking = false) : base("Callback", delayTime, 0.0f, null, Ease.Linear, blocking)
    {
        this.callback = callback;
        this.param = param;
    }

    public override bool UpdateAction()
    {
        return callback(param);
    }

    public override string GetInfo()
    {
        return callback.ToSafeString();
    }
}


public class ActionListAction : Action
{
    ActionList actions;
    public ActionListAction(float delayTime, bool blocking = false) : base("NestedList", delayTime, 0.0f, null, Ease.Linear, blocking)
    {
        actions = new ActionList();
    }

    public override bool UpdateAction()
    {
        actions.UpdateList(deltaTime);
        if (actions.Empty()) { return false; }
        return true;
    }

    public void AddAction(Action action)
    {
        actions.AddAction(action);
    }

    public override string GetInfo()
    {
        return "(" + actions.Size() + ")";
    }
}