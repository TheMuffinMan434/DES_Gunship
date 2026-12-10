using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Actions
{
    public enum Ease { Linear, Ease_In_Cube, Ease_Out_Cube, Ease_InOut_Cube, Ease_In_Sqr, Ease_Out_Sqr, Ease_InOut_Sqr}
    public float delay;
    public float duration;
    public GameObject entity;
    public Ease easeType;
    public bool blocking;

    public float currentTime;
    public float percent;

    public Actions(float delay, float duration, GameObject entity, Ease easeType, bool blocking)
    {
        this.delay = delay;
        this.duration = duration;
        this.entity = entity;
        this.easeType = easeType;
        this.blocking = blocking;
        currentTime = 0.0f;
        percent = 0.0f;
    }

    public virtual bool Update(float dt)
    {
        if(delay > 0.0f)
        {
            delay -= dt;
            if(delay < 0.0f) { delay = 0.0f; }
        }
        else
        {
            currentTime += dt;
            if (currentTime > duration){ currentTime = duration; }
            percent = CalculatePercent(currentTime / (duration == 0.0f? 1.0f : duration));
        }
        return true;
    }

    private float CalculatePercent(float actualPercent)
    {
        switch(easeType)
        {
            case Ease.Linear:
                return actualPercent;
            case Ease.Ease_In_Cube:
                return EasingLibrary.EaseInCube(actualPercent);
            case Ease.Ease_Out_Cube:
                return EasingLibrary.EaseOutCube(actualPercent);
            case Ease.Ease_InOut_Cube:
                return EasingLibrary.EaseInEaseOutCube(actualPercent);
            case Ease.Ease_In_Sqr:
                return EasingLibrary.EaseInSqr(actualPercent);
            case Ease.Ease_Out_Sqr:
                return EasingLibrary.EaseOutSqr(actualPercent);
            case Ease.Ease_InOut_Sqr:
                return EasingLibrary.EaseInEaseOutSqr(actualPercent);
            default:
                return actualPercent;
        }
    }

    public bool IsBlocking()
    {
        if (!blocking) { return false; }
        if(delay > 0.0f) { return false; }
        return true;
    }
}


public class FadeImageAction : Actions
{
    private Image imageComp;
    private float initialA;
    private float targetA;

    bool initialSet;

    public FadeImageAction(float delay, float duration, float startAlpha, float targetAlpha, Image image, Ease easeType, bool blocking) : base(delay, duration, image.gameObject, easeType, blocking)
    {
        imageComp = image;
        initialA = startAlpha;
        targetA = targetAlpha;

        initialSet = true;
    }

    public FadeImageAction(float delay, float duration, float targetAlpha, Image image, Ease easeType, bool blocking) : base(delay, duration, image.gameObject, easeType, blocking)
    {
        imageComp = image;
        targetA = targetAlpha;

        initialSet = false;
    }

    public override bool Update(float dt)
    {
        base.Update(dt);
        if(delay > 0.0f) { return true; }
        if (!imageComp || !imageComp.gameObject || imageComp.gameObject.IsDestroyed()) { return false; }

        if (!initialSet)
        {
            initialA = imageComp.color.a;
            initialSet = true;
        }

        Color newColor = imageComp.color;
        newColor.a = initialA + (targetA - initialA) * percent;
        imageComp.color = newColor;
        if (percent == 1.0f) { return false; }
        return true;
    }
}


public class FadeTextAction : Actions
{
    private TextMeshProUGUI tmp;
    private float initialA;
    private float targetA;

    private bool initialSet;
    public FadeTextAction(float delay, float duration, float startAlpha, float endAlpha, TextMeshProUGUI textComp, Ease ease, bool blocking) : base(delay, duration, textComp.gameObject, ease, blocking)
    {
        tmp = textComp;
        initialA = startAlpha;
        targetA = endAlpha;

        initialSet = true;
    }

    public FadeTextAction(float delay, float duration, float startAlpha, float endAlpha, GameObject textEnt, Ease ease, bool blocking) : base(delay, duration, textEnt, ease, blocking)
    {
        tmp = textEnt.GetComponent<TextMeshProUGUI>();
        initialA = startAlpha;
        targetA = endAlpha;

        initialSet = true;
    }

    public FadeTextAction(float delay, float duration, float endAlpha, TextMeshProUGUI textComp, Ease ease, bool blocking) : base(delay, duration, textComp.gameObject, ease, blocking)
    {
        tmp = textComp;
        targetA = endAlpha;

        initialSet = false;
    }

    public FadeTextAction(float delay, float duration, float endAlpha, GameObject textEnt, Ease ease, bool blocking) : base(delay, duration, textEnt, ease, blocking)
    {
        tmp = textEnt.GetComponent<TextMeshProUGUI>();
        targetA = endAlpha;

        initialSet = false;
    }

    public override bool Update(float dt)
    {
        base.Update(dt);
        if (delay > 0.0f) { return true; }
        if (!tmp || !tmp.gameObject || tmp.gameObject.IsDestroyed()) { return false; }

        if (!initialSet)
        {
            initialA = tmp.color.a;
            initialSet = true;
        }

        Color newColor = tmp.color;
        newColor.a = initialA + (targetA - initialA) * percent;
        tmp.color = newColor;
        if (percent == 1.0f) { return false; }
        return true;
    }
}

public class ChangeColorAction : Actions
{
    private Color startColor;
    private Color endColor;

    private bool initialSet;

    public ChangeColorAction(float delay, float duration, Color startColor, Color endColor, GameObject entity, Ease easeType, bool blocking) : base(delay, duration, entity, easeType, blocking)
    {
        this.startColor = startColor;
        this.endColor = endColor;
        this.initialSet = true;
    }

    public ChangeColorAction(float delay, float duration, Color endColor, GameObject entity, Ease easeType, bool blocking) : base(delay, duration, entity, easeType, blocking)
    {
        this.endColor = endColor;
        this.initialSet = false;
    }

    public override bool Update(float dt)
    {
        base.Update(dt); //Update timers
        if (delay > 0.0f) { return true; }
        if (!entity || entity.IsDestroyed()) { return false; }

        if(!initialSet)
        {
            initialSet = true;
            startColor = entity.GetComponent<SpriteRenderer>().color;
        }

        entity.GetComponent<SpriteRenderer>().color = startColor + (endColor - startColor) * percent;

        if (percent == 1.0f) { return false; }
        return true;
    }
}

public class CallbackAction : Actions
{
    private System.Action callback;
    public CallbackAction(float delay, System.Action callback, bool blocking) : base(delay, 0.0f, null, Ease.Linear, blocking)
    {
        this.callback = callback;
    }

    public override bool Update(float dt)
    {
        base.Update(dt);
        if(delay > 0.0f) { return true; }
        callback();
        return false;
    }
}

public class CallbackAction<T> : Actions
{
    private System.Action<T> callback;
    private T param;
    public CallbackAction(float delay, System.Action<T> callback, T param, bool blocking) : base(delay, 0.0f, null, Ease.Linear, blocking)
    {
        this.callback = callback;
        this.param = param;
    }

    public override bool Update(float dt)
    {
        base.Update(dt);
        if (delay > 0.0f) { return true; }
        callback(param);
        return false;
    }
}

public class CallbackAction<T, U> : Actions
{
    private System.Action<T, U> callback;
    private T param1;
    private U param2;
    public CallbackAction(float delay, System.Action<T, U> callback, T param1, U param2, bool blocking) : base(delay, 0.0f, null, Ease.Linear, blocking)
    {
        this.callback = callback;
        this.param1 = param1;
        this.param2 = param2;
    }

    public override bool Update(float dt)
    {
        base.Update(dt);
        if (delay > 0.0f) { return true; }
        callback(param1, param2);
        return false;
    }
}

public class CallbackAction<T, U, V> : Actions
{
    private System.Action<T, U, V> callback;
    private T param1;
    private U param2;
    private V param3;
    public CallbackAction(float delay, System.Action<T, U, V> callback, T param1, U param2, V param3, bool blocking) : base(delay, 0.0f, null, Ease.Linear, blocking)
    {
        this.callback = callback;
        this.param1 = param1;
        this.param2 = param2;
        this.param3 = param3;
    }

    public override bool Update(float dt)
    {
        base.Update(dt);
        if (delay > 0.0f) { return true; }
        callback(param1, param2, param3);
        return false;
    }
}

public class CallbackUntilAction : Actions
{
    private System.Func<bool> callback;
    public CallbackUntilAction(float delay, System.Func<bool> callback, bool blocking) : base(delay, 0.0f, null, Ease.Linear, blocking)
    {
        this.callback = callback;
    }

    public override bool Update(float dt)
    {
        base.Update(dt);
        if (delay > 0.0f) { return true; }
        return callback();
    }
}

public class CallbackUntilAction<T> : Actions
{
    private System.Func<T, bool> callback;
    T param;
    public CallbackUntilAction(float delay, System.Func<T, bool> callback, T param, bool blocking) : base(delay, 0.0f, null, Ease.Linear, blocking)
    {
        this.callback = callback;
        this.param = param;
    }

    public override bool Update(float dt)
    {
        base.Update(dt);
        if (delay > 0.0f) { return true; }
        return callback(param);
    }
}

public class CallbackUntilAction<T, U> : Actions
{
    private System.Func<T, U, bool> callback;
    private T param1;
    private U param2;
    public CallbackUntilAction(float delay, System.Func<T, U, bool> callback, T param1, U param2, bool blocking) : base(delay, 0.0f, null, Ease.Linear, blocking)
    {
        this.callback = callback;
        this.param1 = param1;
        this.param2 = param2;
    }

    public override bool Update(float dt)
    {
        base.Update(dt);
        if (delay > 0.0f) { return true; }
        return callback(param1, param2);
    }
}


public class KnockbackAction: Actions
{
    private Rigidbody rb;
    private Vector3 accel;
    //private Vector3 direction;

    public KnockbackAction(float delay, float duration, Rigidbody rb, Vector3 initalForce, bool blocking = false) : base(delay, duration, rb.gameObject, Ease.Linear, blocking)
    {
        this.rb = rb;
        accel = initalForce * (1.0f/duration);
    }

    public override bool Update(float dt)
    {
        base.Update(dt);
        if (delay > 0.0f) { return true; }
        if (entity.IsDestroyed()) { return false; }

        rb.AddForce(-accel * Time.deltaTime);

        if(percent == 1.0f) { return false; } //Time up
        return true;
    }
}

public class ShakeAction : Actions
{
    Vector3 originalPos;
    float originalRot;
    float xRange;
    float yRange;
    float rotRange;

    public ShakeAction(float delay, float duration, Vector3 pos, float rot, float xRange, float yRange, float rotRange, GameObject entity, Ease easeType, bool blocking) : base(delay, duration, entity, easeType, blocking)
    {
        originalPos = pos;
        originalRot = rot;
        this.xRange = xRange;
        this.yRange = yRange;
        this.rotRange = rotRange;
    }

    public override bool Update(float dt)
    {
        base.Update(dt);
        if (delay > 0.0f) { return true; }
        if (!entity || entity.IsDestroyed()) { return false; }

        entity.transform.localPosition = originalPos + new Vector3(UnityEngine.Random.Range(-xRange, xRange), UnityEngine.Random.Range(-yRange, yRange), 0.0f);
        entity.transform.localRotation = Quaternion.Euler(entity.transform.rotation.eulerAngles.x, entity.transform.rotation.eulerAngles.y, originalRot + UnityEngine.Random.Range(-rotRange, rotRange));

        if(percent == 1.0f)
        {
            entity.transform.localPosition = originalPos;
            entity.transform.localRotation = Quaternion.Euler(entity.transform.rotation.eulerAngles.x, entity.transform.rotation.eulerAngles.y, originalRot);
            return false;
        }
        return true;
    }
}

public class ShakeUpAction : Actions
{
    Vector3 originalPos;
    float originalRot;
    float xRange;
    float yRange;
    float rotRange;

    public ShakeUpAction(float delay, float duration, Vector3 pos, float rot, float xRange, float yRange, float rotRange, GameObject entity, Ease easeType, bool blocking) : base(delay, duration, entity, easeType, blocking)
    {
        originalPos = pos;
        originalRot = rot;
        this.xRange = xRange;
        this.yRange = yRange;
        this.rotRange = rotRange;
    }

    public override bool Update(float dt)
    {
        base.Update(dt);
        if (delay > 0.0f) { return true; }
        if (!entity || entity.IsDestroyed()) { return false; }

        entity.transform.localPosition = originalPos + new Vector3(UnityEngine.Random.Range(-xRange, xRange) * percent, UnityEngine.Random.Range(-yRange, yRange) * percent, 0.0f);
        entity.transform.localRotation = Quaternion.Euler(entity.transform.rotation.eulerAngles.x, entity.transform.rotation.eulerAngles.y, originalRot + UnityEngine.Random.Range(-rotRange, rotRange) * percent);

        if (percent == 1.0f)
        {
            entity.transform.localPosition = originalPos;
            entity.transform.localRotation = Quaternion.Euler(entity.transform.rotation.eulerAngles.x, entity.transform.rotation.eulerAngles.y, originalRot);
            return false;
        }
        return true;
    }
}

public class ShakeDownAction : Actions
{
    Vector3 originalPos;
    float originalRot;
    float xRange;
    float yRange;
    float rotRange;

    public ShakeDownAction(float delay, float duration, Vector3 pos, float rot, float xRange, float yRange, float rotRange, GameObject entity, Ease easeType, bool blocking) : base(delay, duration, entity, easeType, blocking)
    {
        originalPos = pos;
        originalRot = rot;
        this.xRange = xRange;
        this.yRange = yRange;
        this.rotRange = rotRange;
    }

    public override bool Update(float dt)
    {
        base.Update(dt);
        if (delay > 0.0f) { return true; }
        if (!entity || entity.IsDestroyed()) { return false; }

        float altPercent = 1.0f - percent;

        entity.transform.localPosition = originalPos + new Vector3(UnityEngine.Random.Range(-xRange, xRange) * altPercent, UnityEngine.Random.Range(-yRange, yRange) * altPercent, 0.0f);
        entity.transform.localRotation = Quaternion.Euler(entity.transform.rotation.eulerAngles.x, entity.transform.rotation.eulerAngles.y, originalRot + UnityEngine.Random.Range(-rotRange, rotRange) * altPercent);

        if (percent == 1.0f)
        {
            entity.transform.localPosition = originalPos;
            entity.transform.localRotation = Quaternion.Euler(entity.transform.rotation.eulerAngles.x, entity.transform.rotation.eulerAngles.y, originalRot);
            return false;
        }
        return true;
    }
}

