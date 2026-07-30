// Decompiled with JetBrains decompiler
// Type: OTween
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class OTween : MonoBehaviour
{
  public string id;
  public GameObject target;
  public OTween.EaseType easeType;
  public float delayToStart;
  public float duration;
  public bool isStart;
  public string startCallBack;
  public string updateCallBack;
  public string endCallBack;
  private float startValue1;
  private float startValue2;
  private float startValue3;
  private float endValue1;
  private float endValue2;
  private float endValue3;
  private float startTime;
  private OTween.VariableType variableType;
  private static List<OTween> tweens = new List<OTween>();

  private void Update()
  {
    if (!this.isStart)
      return;
    float time = Time.realtimeSinceStartup - this.startTime;
    float v1 = 0.0f;
    float v2 = 0.0f;
    float v3 = 0.0f;
    if ((double) time < (double) this.duration)
    {
      switch (this.variableType)
      {
        case OTween.VariableType.Float:
          v1 = this.UpdateTween(this.startValue1, this.endValue1, time);
          break;
        case OTween.VariableType.V3:
          v1 = this.UpdateTween(this.startValue1, this.endValue1, time);
          v2 = this.UpdateTween(this.startValue2, this.endValue2, time);
          v3 = this.UpdateTween(this.startValue3, this.endValue3, time);
          break;
        case OTween.VariableType.V2:
          v1 = this.UpdateTween(this.startValue1, this.endValue1, time);
          v2 = this.UpdateTween(this.startValue2, this.endValue2, time);
          break;
      }
      this.SendUpdate(v1, v2, v3);
    }
    else
    {
      this.SendUpdate(this.endValue1, this.endValue2, this.endValue3);
      if (string.IsNullOrEmpty(this.endCallBack))
        return;
      this.target.SendMessage(this.endCallBack, SendMessageOptions.DontRequireReceiver);
      OTween.tweens.Remove(this);
      UnityEngine.Object.Destroy((UnityEngine.Object) this);
    }
  }

  private float UpdateTween(float start, float end, float time)
  {
    float num = 0.0f;
    switch (this.easeType)
    {
      case OTween.EaseType.Linear:
        num = this.Linear(time, start, end, this.duration);
        break;
      case OTween.EaseType.CubicIn:
        num = this.CubicIn(time, start, end, this.duration);
        break;
      case OTween.EaseType.CubicOut:
        num = this.CubicOut(time, start, end, this.duration);
        break;
      case OTween.EaseType.BounceIn:
        num = this.BounceIn(time, start, end, this.duration);
        break;
      case OTween.EaseType.BounceOut:
        num = this.BounceOut(time, start, end, this.duration);
        break;
      case OTween.EaseType.ElasticIn:
        num = this.ElasticIn(time, start, end, this.duration);
        break;
      case OTween.EaseType.ElasticOut:
        num = this.ElasticOut(time, start, end, this.duration);
        break;
    }
    return num;
  }

  private void SendUpdate(float v1, float v2, float v3)
  {
    switch (this.variableType)
    {
      case OTween.VariableType.Float:
        if (string.IsNullOrEmpty(this.updateCallBack))
          break;
        this.target.SendMessage(this.updateCallBack, (object) v1, SendMessageOptions.DontRequireReceiver);
        break;
      case OTween.VariableType.V3:
        if (string.IsNullOrEmpty(this.updateCallBack))
          break;
        this.target.SendMessage(this.updateCallBack, (object) new Vector3(v1, v2, v3), SendMessageOptions.DontRequireReceiver);
        break;
      case OTween.VariableType.V2:
        if (string.IsNullOrEmpty(this.updateCallBack))
          break;
        this.target.SendMessage(this.updateCallBack, (object) new Vector2(v1, v2), SendMessageOptions.DontRequireReceiver);
        break;
    }
  }

  private IEnumerator LaunchEase()
  {
    yield return (object) new WaitForSeconds(this.delayToStart);
    this.isStart = true;
    this.startTime = Time.realtimeSinceStartup;
    if (!string.IsNullOrEmpty(this.startCallBack))
      this.target.SendMessage(this.startCallBack, SendMessageOptions.DontRequireReceiver);
  }

  private float Linear(float t, float start, float end, float d) => (end - start) * t / d + start;

  private float BounceIn(float t, float start, float end, float d)
  {
    end -= start;
    return end - this.BounceOut(d - t, 0.0f, end, d) + start;
  }

  private float BounceOut(float t, float start, float end, float d)
  {
    float num = 121f / 16f;
    t /= d;
    end -= start;
    if ((double) t < 0.36363637447357178)
      return end * (num * t * t) + start;
    if ((double) t < 0.72727274894714355)
    {
      t -= 0.545454562f;
      return end * (float) ((double) num * (double) t * (double) t + 0.75) + start;
    }
    if ((double) t < 10.0 / 11.0)
    {
      t -= 0.8181818f;
      return end * (float) ((double) num * (double) t * (double) t + 15.0 / 16.0) + start;
    }
    t -= 0.954545438f;
    return end * (float) ((double) num * (double) t * (double) t + 63.0 / 64.0) + start;
  }

  private float CubicIn(float t, float start, float end, float d)
  {
    t /= d;
    end -= start;
    return end * t * t * t + start;
  }

  private float CubicOut(float t, float start, float end, float d)
  {
    t /= d;
    --t;
    end -= start;
    return end * (float) ((double) t * (double) t * (double) t + 1.0) + start;
  }

  private float ElasticIn(float t, float start, float end, float d)
  {
    end -= start;
    float num1 = d * 0.3f;
    float num2 = 0.0f;
    if ((double) t == 0.0)
      return start;
    if ((double) (t /= d) == 1.0)
      return start + end;
    float num3;
    if ((double) num2 == 0.0 || (double) num2 < (double) Mathf.Abs(end))
    {
      num2 = end;
      num3 = num1 / 4f;
    }
    else
      num3 = num1 / 6.28318548f * Mathf.Asin(end / num2);
    return (float) -((double) num2 * (double) Mathf.Pow(2f, 10f * --t) * (double) Mathf.Sin((float) (((double) t * (double) d - (double) num3) * 6.2831854820251465) / num1)) + start;
  }

  private float ElasticOut(float t, float start, float end, float d)
  {
    end -= start;
    float num1 = d * 0.3f;
    float num2 = 0.0f;
    if ((double) t == 0.0)
      return start;
    if ((double) (t /= d) == 1.0)
      return start + end;
    float num3;
    if ((double) num2 == 0.0 || (double) num2 < (double) Mathf.Abs(end))
    {
      num2 = end;
      num3 = num1 * 0.25f;
    }
    else
      num3 = num1 / 6.28318548f * Mathf.Asin(end / num2);
    return num2 * Mathf.Pow(2f, -10f * t) * Mathf.Sin((float) (((double) t * (double) d - (double) num3) * 6.2831854820251465) / num1) + end + start;
  }

  private void StartEase() => this.StartCoroutine("LaunchEase");

  public static string ValueTo(
    GameObject obj,
    OTween.EaseType easeType,
    object startValue,
    object endValue,
    float duration,
    float delaytToStart = 0.0f,
    string startCallBack = "",
    string updateCallBack = "",
    string endCallBack = "")
  {
    OTween otween = obj.AddComponent<OTween>();
    otween.target = obj;
    otween.easeType = easeType;
    otween.delayToStart = delaytToStart;
    otween.duration = duration;
    otween.isStart = false;
    otween.startCallBack = startCallBack;
    otween.updateCallBack = updateCallBack;
    otween.endCallBack = endCallBack;
    otween.id = Guid.NewGuid().ToString();
    if (startValue.GetType() == typeof (float))
    {
      otween.variableType = OTween.VariableType.Float;
      otween.startValue1 = (float) startValue;
      otween.endValue1 = (float) endValue;
    }
    else if (startValue.GetType() == typeof (Vector2))
    {
      otween.variableType = OTween.VariableType.V2;
      otween.startValue1 = ((Vector2) startValue).x;
      otween.startValue2 = ((Vector2) startValue).y;
      otween.endValue1 = ((Vector2) endValue).x;
      otween.endValue2 = ((Vector2) endValue).y;
    }
    else if (startValue.GetType() == typeof (Vector3))
    {
      otween.variableType = OTween.VariableType.V3;
      otween.startValue1 = ((Vector3) startValue).x;
      otween.startValue2 = ((Vector3) startValue).y;
      otween.startValue3 = ((Vector3) startValue).z;
      otween.endValue1 = ((Vector3) endValue).x;
      otween.endValue2 = ((Vector3) endValue).y;
      otween.endValue3 = ((Vector3) endValue).z;
    }
    OTween.tweens.Add(otween);
    otween.StartEase();
    return otween.id;
  }

  public static void UpdateEndValue(string tweenId, object endValue)
  {
    int index = OTween.tweens.FindIndex((Predicate<OTween>) (t => t.id == tweenId));
    if (index <= -1)
      return;
    if (endValue.GetType() == typeof (float))
      OTween.tweens[index].endValue1 = (float) endValue;
    else if (endValue.GetType() == typeof (Vector2))
    {
      OTween.tweens[index].endValue1 = ((Vector2) endValue).x;
      OTween.tweens[index].endValue2 = ((Vector2) endValue).y;
    }
    else
    {
      if (!(endValue.GetType() == typeof (Vector3)))
        return;
      OTween.tweens[index].endValue1 = ((Vector3) endValue).x;
      OTween.tweens[index].endValue2 = ((Vector3) endValue).y;
      OTween.tweens[index].endValue3 = ((Vector3) endValue).z;
    }
  }

  public static void StopTween(GameObject obj)
  {
    for (int index = 0; index < OTween.tweens.Count; ++index)
    {
      if ((UnityEngine.Object) OTween.tweens[index].target == (UnityEngine.Object) obj)
      {
        OTween.tweens[index].StopAllCoroutines();
        UnityEngine.Object.Destroy((UnityEngine.Object) OTween.tweens[index]);
        OTween.tweens.RemoveAt(index);
        --index;
      }
    }
  }

  public enum EaseType
  {
    Linear,
    CubicIn,
    CubicOut,
    BounceIn,
    BounceOut,
    ElasticIn,
    ElasticOut,
  }

  private enum VariableType
  {
    Float,
    V3,
    V2,
  }
}
