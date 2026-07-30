// Decompiled with JetBrains decompiler
// Type: AnimSystem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class AnimSystem : Singleton<AnimSystem>
{
  public List<AnimData> animList = new List<AnimData>();
  public List<AnimData> removeList = new List<AnimData>();

  public override void Init()
  {
    base.Init();
    MonoEventManager.s_OnApplicationUpdate += new ApplicationVoidCallback(this.Update);
    MonoEventManager.s_OnApplicationQuit += new ApplicationVoidCallback(this.OnApplicationQuit);
  }

  public void OnApplicationQuit()
  {
    MonoEventManager.s_OnApplicationUpdate -= new ApplicationVoidCallback(this.Update);
    MonoEventManager.s_OnApplicationQuit -= new ApplicationVoidCallback(this.OnApplicationQuit);
  }

  public static AnimData UguiColor(
    GameObject animObject,
    Color? from,
    Color to,
    float time = 0.5f,
    float delayTime = 0.0f,
    AnimCallBack callBack = null,
    object[] parameter = null,
    InterpType interp = InterpType.Default,
    bool isChild = true,
    bool IsIgnoreTimeScale = false,
    RepeatType repeatType = RepeatType.Once,
    int repeatCount = -1)
  {
    Color color = from ?? Color.white;
    if (!from.HasValue && (Object) animObject.GetComponent<Graphic>() != (Object) null)
      color = from ?? animObject.GetComponent<Graphic>().color;
    AnimData animData = new AnimData();
    animData.m_animGameObejct = animObject;
    animData.m_animType = AnimType.UGUI_Color;
    animData.m_fromColor = color;
    animData.m_toColor = to;
    animData.m_isChild = isChild;
    animData.m_delayTime = delayTime;
    animData.m_totalTime = time;
    animData.m_interpolationType = interp;
    animData.m_repeatType = repeatType;
    animData.m_repeatCount = repeatCount;
    animData.m_ignoreTimeScale = IsIgnoreTimeScale;
    animData.m_callBack = callBack;
    animData.m_parameter = parameter;
    animData.Init();
    Singleton<AnimSystem>.GetInstance().animList.Add(animData);
    return animData;
  }

  public static AnimData UguiAlpha(
    GameObject animObject,
    float? from,
    float to,
    float time = 0.5f,
    float delayTime = 0.0f,
    AnimCallBack callBack = null,
    object[] parameter = null,
    InterpType interp = InterpType.Default,
    bool isChild = true,
    bool IsIgnoreTimeScale = false,
    RepeatType repeatType = RepeatType.Once,
    int repeatCount = -1)
  {
    float num = (float) (from ?? 1.0);
    if (!from.HasValue && (Object) animObject.GetComponent<Graphic>() != (Object) null)
      num = (float) (from ?? (double) animObject.GetComponent<Graphic>().color.a);
    AnimData animData = new AnimData();
    animData.m_animGameObejct = animObject;
    animData.m_animType = AnimType.UGUI_Alpha;
    animData.m_fromFloat = num;
    animData.m_toFloat = to;
    animData.m_isChild = isChild;
    animData.m_delayTime = delayTime;
    animData.m_totalTime = time;
    animData.m_interpolationType = interp;
    animData.m_repeatType = repeatType;
    animData.m_repeatCount = repeatCount;
    animData.m_ignoreTimeScale = IsIgnoreTimeScale;
    animData.m_callBack = callBack;
    animData.m_parameter = parameter;
    animData.Init();
    Singleton<AnimSystem>.GetInstance().animList.Add(animData);
    return animData;
  }

  public static AnimData UguiMove(
    GameObject animObject,
    Vector3? from,
    Vector3 to,
    float time = 0.5f,
    float delayTime = 0.0f,
    AnimCallBack callBack = null,
    object[] parameter = null,
    InterpType interp = InterpType.Default,
    bool IsIgnoreTimeScale = false,
    RepeatType repeatType = RepeatType.Once,
    int repeatCount = -1)
  {
    Vector3 vector3 = from ?? (Vector3) animObject.GetComponent<RectTransform>().anchoredPosition;
    AnimData animData = new AnimData();
    animData.m_animGameObejct = animObject;
    animData.m_animType = AnimType.UGUI_AnchoredPosition;
    animData.m_fromV3 = vector3;
    animData.m_toV3 = to;
    animData.m_delayTime = delayTime;
    animData.m_totalTime = time;
    animData.m_interpolationType = interp;
    animData.m_repeatType = repeatType;
    animData.m_repeatCount = repeatCount;
    animData.m_ignoreTimeScale = IsIgnoreTimeScale;
    animData.m_callBack = callBack;
    animData.m_parameter = parameter;
    animData.Init();
    Singleton<AnimSystem>.GetInstance().animList.Add(animData);
    return animData;
  }

  public static AnimData UguiSizeDelta(
    GameObject animObject,
    Vector2? from,
    Vector2 to,
    float time = 0.5f,
    float delayTime = 0.0f,
    AnimCallBack callBack = null,
    object[] parameter = null,
    InterpType interp = InterpType.Default,
    bool IsIgnoreTimeScale = false,
    RepeatType repeatType = RepeatType.Once,
    int repeatCount = -1)
  {
    Vector2 vector2 = from ?? animObject.GetComponent<RectTransform>().sizeDelta;
    AnimData animData = new AnimData();
    animData.m_animGameObejct = animObject;
    animData.m_animType = AnimType.UGUI_SizeDetal;
    animData.m_fromV2 = vector2;
    animData.m_toV2 = to;
    animData.m_delayTime = delayTime;
    animData.m_totalTime = time;
    animData.m_interpolationType = interp;
    animData.m_repeatType = repeatType;
    animData.m_repeatCount = repeatCount;
    animData.m_ignoreTimeScale = IsIgnoreTimeScale;
    animData.m_callBack = callBack;
    animData.m_parameter = parameter;
    animData.Init();
    Singleton<AnimSystem>.GetInstance().animList.Add(animData);
    return animData;
  }

  public static AnimData ColorTo(
    GameObject animObject,
    Color from,
    Color to,
    float time = 0.5f,
    float delayTime = 0.0f,
    AnimCallBack callBack = null,
    object[] parameter = null,
    InterpType interp = InterpType.Default,
    bool isChild = true,
    bool IsIgnoreTimeScale = false,
    RepeatType repeatType = RepeatType.Once,
    int repeatCount = -1)
  {
    AnimData animData = new AnimData();
    animData.m_animGameObejct = animObject;
    animData.m_animType = AnimType.Color;
    animData.m_fromColor = from;
    animData.m_toColor = to;
    animData.m_isChild = isChild;
    animData.m_delayTime = delayTime;
    animData.m_totalTime = time;
    animData.m_interpolationType = interp;
    animData.m_repeatType = repeatType;
    animData.m_repeatCount = repeatCount;
    animData.m_ignoreTimeScale = IsIgnoreTimeScale;
    animData.m_callBack = callBack;
    animData.m_parameter = parameter;
    animData.Init();
    Singleton<AnimSystem>.GetInstance().animList.Add(animData);
    return animData;
  }

  public static AnimData AlphaTo(
    GameObject animObject,
    float from,
    float to,
    float time = 0.5f,
    float delayTime = 0.0f,
    AnimCallBack callBack = null,
    object[] parameter = null,
    InterpType interp = InterpType.Default,
    bool IsIgnoreTimeScale = false,
    RepeatType repeatType = RepeatType.Once,
    int repeatCount = -1,
    bool isChild = true)
  {
    AnimData animData = new AnimData();
    animData.m_animGameObejct = animObject;
    animData.m_animType = AnimType.Alpha;
    animData.m_fromFloat = from;
    animData.m_toFloat = to;
    animData.m_isChild = isChild;
    animData.m_delayTime = delayTime;
    animData.m_totalTime = time;
    animData.m_interpolationType = interp;
    animData.m_repeatType = repeatType;
    animData.m_repeatCount = repeatCount;
    animData.m_ignoreTimeScale = IsIgnoreTimeScale;
    animData.m_callBack = callBack;
    animData.m_parameter = parameter;
    animData.Init();
    Singleton<AnimSystem>.GetInstance().animList.Add(animData);
    return animData;
  }

  public static AnimData Move(
    GameObject animObject,
    Vector3? from,
    Vector3 to,
    float delayTime = 0.0f,
    float time = 0.5f,
    bool isLocal = true,
    AnimCallBack callBack = null,
    object[] parameter = null,
    InterpType interp = InterpType.Default,
    bool IsIgnoreTimeScale = false,
    RepeatType repeatType = RepeatType.Once,
    int repeatCount = -1,
    Transform toTransform = null)
  {
    Vector3 vector3;
    AnimType animType;
    if (isLocal)
    {
      vector3 = from ?? animObject.transform.localPosition;
      animType = AnimType.LocalPosition;
    }
    else
    {
      vector3 = from ?? animObject.transform.position;
      animType = AnimType.Position;
    }
    AnimData animData = new AnimData();
    animData.m_animGameObejct = animObject;
    animData.m_animType = animType;
    animData.m_fromV3 = vector3;
    animData.m_toV3 = to;
    animData.m_isLocal = isLocal;
    animData.m_toTransform = toTransform;
    animData.m_delayTime = delayTime;
    animData.m_totalTime = time;
    animData.m_interpolationType = interp;
    animData.m_repeatType = repeatType;
    animData.m_repeatCount = repeatCount;
    animData.m_ignoreTimeScale = IsIgnoreTimeScale;
    animData.m_callBack = callBack;
    animData.m_parameter = parameter;
    animData.Init();
    Singleton<AnimSystem>.GetInstance().animList.Add(animData);
    return animData;
  }

  public static AnimData Rotate(
    GameObject animObject,
    Vector3? from,
    Vector3 to,
    float time = 0.5f,
    float delayTime = 0.0f,
    bool isLocal = true,
    AnimCallBack callBack = null,
    object[] parameter = null,
    InterpType interp = InterpType.Default,
    bool IsIgnoreTimeScale = false,
    RepeatType repeatType = RepeatType.Once,
    int repeatCount = -1)
  {
    Vector3 vector3;
    AnimType animType;
    if (isLocal)
    {
      vector3 = from ?? animObject.transform.localEulerAngles;
      animType = AnimType.LocalRotate;
    }
    else
    {
      vector3 = from ?? animObject.transform.eulerAngles;
      animType = AnimType.Rotate;
    }
    AnimData animData = new AnimData();
    animData.m_animGameObejct = animObject;
    animData.m_animType = animType;
    animData.m_fromV3 = vector3;
    animData.m_toV3 = to;
    animData.m_isLocal = isLocal;
    animData.m_delayTime = delayTime;
    animData.m_totalTime = time;
    animData.m_interpolationType = interp;
    animData.m_repeatType = repeatType;
    animData.m_repeatCount = repeatCount;
    animData.m_ignoreTimeScale = IsIgnoreTimeScale;
    animData.m_callBack = callBack;
    animData.m_parameter = parameter;
    animData.Init();
    Singleton<AnimSystem>.GetInstance().animList.Add(animData);
    return animData;
  }

  public static AnimData Rotation(
    GameObject animObject,
    Quaternion? from,
    Quaternion to,
    float time = 0.5f,
    float delayTime = 0.0f,
    bool isLocal = true,
    AnimCallBack callBack = null,
    object[] parameter = null,
    InterpType interp = InterpType.Default,
    bool IsIgnoreTimeScale = false,
    RepeatType repeatType = RepeatType.Once,
    int repeatCount = -1)
  {
    Quaternion quaternion;
    AnimType animType;
    if (isLocal)
    {
      quaternion = from ?? animObject.transform.localRotation;
      animType = AnimType.LocalRotation;
    }
    else
    {
      quaternion = from ?? animObject.transform.rotation;
      animType = AnimType.Rotation;
    }
    AnimData animData = new AnimData();
    animData.m_animGameObejct = animObject;
    animData.m_animType = animType;
    animData.m_fromQ4 = quaternion;
    animData.m_toQ4 = to;
    animData.m_isLocal = isLocal;
    animData.m_delayTime = delayTime;
    animData.m_totalTime = time;
    animData.m_interpolationType = interp;
    animData.m_repeatType = repeatType;
    animData.m_repeatCount = repeatCount;
    animData.m_ignoreTimeScale = IsIgnoreTimeScale;
    animData.m_callBack = callBack;
    animData.m_parameter = parameter;
    animData.Init();
    Singleton<AnimSystem>.GetInstance().animList.Add(animData);
    return animData;
  }

  public static AnimData Rotation(
    GameObject animObject,
    Vector3? from,
    Vector3 to,
    float time = 0.5f,
    float delayTime = 0.0f,
    bool isLocal = true,
    AnimCallBack callBack = null,
    object[] parameter = null,
    InterpType interp = InterpType.Default,
    bool IsIgnoreTimeScale = false,
    RepeatType repeatType = RepeatType.Once,
    int repeatCount = -1)
  {
    Quaternion? from1 = new Quaternion?();
    if (from.HasValue)
      from1 = new Quaternion?(Quaternion.Euler(from.Value));
    return AnimSystem.Rotation(animObject, from1, Quaternion.Euler(to), time, delayTime, isLocal, callBack, parameter, interp, IsIgnoreTimeScale, repeatType, repeatCount);
  }

  public static AnimData Scale(
    GameObject animObject,
    Vector3? from,
    Vector3 to,
    float time = 0.5f,
    AnimCallBack callBack = null,
    object[] parameter = null,
    InterpType interp = InterpType.Default,
    bool IsIgnoreTimeScale = false,
    RepeatType repeatType = RepeatType.Once,
    int repeatCount = -1,
    float delayTime = 0.0f)
  {
    Vector3 vector3 = from ?? animObject.transform.localScale;
    AnimData animData = new AnimData();
    animData.m_animGameObejct = animObject;
    animData.m_animType = AnimType.LocalScale;
    animData.m_fromV3 = vector3;
    animData.m_toV3 = to;
    animData.m_delayTime = delayTime;
    animData.m_totalTime = time;
    animData.m_interpolationType = interp;
    animData.m_repeatType = repeatType;
    animData.m_repeatCount = repeatCount;
    animData.m_ignoreTimeScale = IsIgnoreTimeScale;
    animData.m_callBack = callBack;
    animData.m_parameter = parameter;
    animData.Init();
    Singleton<AnimSystem>.GetInstance().animList.Add(animData);
    return animData;
  }

  public static AnimData CustomMethodToFloat(
    AnimCustomMethodFloat method,
    float from,
    float to,
    float time = 0.5f,
    float delayTime = 0.0f,
    AnimCallBack callBack = null,
    object[] parameter = null,
    InterpType interp = InterpType.Default,
    bool IsIgnoreTimeScale = false,
    RepeatType repeatType = RepeatType.Once,
    int repeatCount = -1)
  {
    AnimData animData = new AnimData();
    animData.m_animType = AnimType.Custom_Float;
    animData.m_fromFloat = from;
    animData.m_toFloat = to;
    animData.m_customMethodFloat = method;
    animData.m_delayTime = delayTime;
    animData.m_totalTime = time;
    animData.m_interpolationType = interp;
    animData.m_repeatType = repeatType;
    animData.m_repeatCount = repeatCount;
    animData.m_ignoreTimeScale = IsIgnoreTimeScale;
    animData.m_callBack = callBack;
    animData.m_parameter = parameter;
    animData.Init();
    Singleton<AnimSystem>.GetInstance().animList.Add(animData);
    return animData;
  }

  public static AnimData CustomMethodToVector2(
    AnimCustomMethodVector2 method,
    Vector2 from,
    Vector2 to,
    float time = 0.5f,
    float delayTime = 0.0f,
    AnimCallBack callBack = null,
    object[] parameter = null,
    InterpType interp = InterpType.Default,
    bool IsIgnoreTimeScale = false,
    RepeatType repeatType = RepeatType.Once,
    int repeatCount = -1)
  {
    AnimData vector2 = new AnimData();
    vector2.m_animType = AnimType.Custom_Vector2;
    vector2.m_fromV2 = from;
    vector2.m_toV2 = to;
    vector2.m_customMethodV2 = method;
    vector2.m_delayTime = delayTime;
    vector2.m_totalTime = time;
    vector2.m_interpolationType = interp;
    vector2.m_repeatType = repeatType;
    vector2.m_repeatCount = repeatCount;
    vector2.m_ignoreTimeScale = IsIgnoreTimeScale;
    vector2.m_callBack = callBack;
    vector2.m_parameter = parameter;
    vector2.Init();
    Singleton<AnimSystem>.GetInstance().animList.Add(vector2);
    return vector2;
  }

  public static AnimData CustomMethodToVector3(
    AnimCustomMethodVector3 method,
    Vector3 from,
    Vector3 to,
    float time = 0.5f,
    float delayTime = 0.0f,
    AnimCallBack callBack = null,
    object[] parameter = null,
    InterpType interp = InterpType.Default,
    bool IsIgnoreTimeScale = false,
    RepeatType repeatType = RepeatType.Once,
    int repeatCount = -1)
  {
    AnimData vector3 = new AnimData();
    vector3.m_animType = AnimType.Custom_Vector3;
    vector3.m_fromV3 = from;
    vector3.m_toV3 = to;
    vector3.m_customMethodV3 = method;
    vector3.m_delayTime = delayTime;
    vector3.m_totalTime = time;
    vector3.m_interpolationType = interp;
    vector3.m_repeatType = repeatType;
    vector3.m_repeatCount = repeatCount;
    vector3.m_ignoreTimeScale = IsIgnoreTimeScale;
    vector3.m_callBack = callBack;
    vector3.m_parameter = parameter;
    vector3.Init();
    Singleton<AnimSystem>.GetInstance().animList.Add(vector3);
    return vector3;
  }

  public static AnimData CustomMethodToVector4(
    AnimCustomMethodVector4 method,
    Vector4 from,
    Vector4 to,
    float time = 0.5f,
    float delayTime = 0.0f,
    AnimCallBack callBack = null,
    object[] parameter = null,
    InterpType interp = InterpType.Default,
    bool IsIgnoreTimeScale = false,
    RepeatType repeatType = RepeatType.Once,
    int repeatCount = -1)
  {
    AnimData vector4 = new AnimData();
    vector4.m_animType = AnimType.Custom_Vector4;
    vector4.m_fromV4 = from;
    vector4.m_toV4 = to;
    vector4.m_customMethodV4 = method;
    vector4.m_delayTime = delayTime;
    vector4.m_totalTime = time;
    vector4.m_interpolationType = interp;
    vector4.m_repeatType = repeatType;
    vector4.m_repeatCount = repeatCount;
    vector4.m_ignoreTimeScale = IsIgnoreTimeScale;
    vector4.m_callBack = callBack;
    vector4.m_parameter = parameter;
    vector4.Init();
    Singleton<AnimSystem>.GetInstance().animList.Add(vector4);
    return vector4;
  }

  public static AnimData BezierMove(
    GameObject animObject,
    Vector3? from,
    Vector3 to,
    Vector3[] bezier_contral,
    float time = 0.5f,
    float delayTime = 0.0f,
    AnimCallBack callBack = null,
    object[] parameter = null,
    RepeatType repeatType = RepeatType.Once,
    int repeatCount = -1,
    InterpType interp = InterpType.Default,
    bool isLocal = true,
    PathType bezierMoveType = PathType.Bezier2)
  {
    AnimData animData = new AnimData();
    if (isLocal)
    {
      animData.m_animType = AnimType.LocalPosition;
      animData.m_fromV3 = from ?? animObject.transform.localPosition;
    }
    else
    {
      animData.m_animType = AnimType.Position;
      animData.m_fromV3 = from ?? animObject.transform.position;
    }
    animData.m_animGameObejct = animObject;
    animData.m_toV3 = to;
    animData.m_isLocal = isLocal;
    animData.m_pathType = bezierMoveType;
    animData.m_v3Contral = bezier_contral;
    animData.m_delayTime = delayTime;
    animData.m_totalTime = time;
    animData.m_interpolationType = interp;
    animData.m_repeatType = repeatType;
    animData.m_repeatCount = repeatCount;
    animData.m_callBack = callBack;
    animData.m_parameter = parameter;
    animData.Init();
    Singleton<AnimSystem>.GetInstance().animList.Add(animData);
    return animData;
  }

  public static AnimData BezierMove(
    GameObject animObject,
    Vector3 to,
    Vector3[] t_Bezier_contral,
    float time = 0.5f,
    AnimCallBack callBack = null,
    object[] parameter = null,
    InterpType interp = InterpType.Default,
    RepeatType repeatType = RepeatType.Once,
    bool isLocal = true,
    PathType bezierMoveType = PathType.Bezier2)
  {
    Vector3 vector3 = !isLocal ? animObject.transform.position : animObject.transform.localPosition;
    return AnimSystem.BezierMove(animObject, new Vector3?(vector3), to, t_Bezier_contral, time, callBack: callBack, parameter: parameter, repeatType: repeatType, interp: interp, isLocal: isLocal, bezierMoveType: bezierMoveType);
  }

  public static AnimData BezierMove(
    GameObject animObject,
    Vector3? from,
    Vector3 to,
    float time,
    float[] t_Bezier_contralRadius,
    RepeatType repeatType,
    AnimCallBack callBack = null,
    object[] parameter = null,
    int repeatCount = -1,
    float delayTime = 0.0f,
    InterpType interp = InterpType.Default,
    bool isLocal = true,
    PathType bezierMoveType = PathType.Bezier2)
  {
    AnimData animData = new AnimData();
    if (isLocal)
    {
      animData.m_animType = AnimType.LocalPosition;
      animData.m_fromV3 = from ?? animObject.transform.localPosition;
    }
    else
    {
      animData.m_animType = AnimType.Position;
      animData.m_fromV3 = from ?? animObject.transform.position;
    }
    animData.m_animGameObejct = animObject;
    animData.m_toV3 = to;
    animData.m_isLocal = isLocal;
    animData.m_pathType = bezierMoveType;
    animData.m_floatContral = t_Bezier_contralRadius;
    animData.m_delayTime = delayTime;
    animData.m_totalTime = time;
    animData.m_interpolationType = interp;
    animData.m_repeatType = repeatType;
    animData.m_repeatCount = repeatCount;
    animData.m_callBack = callBack;
    animData.m_parameter = parameter;
    animData.Init();
    Singleton<AnimSystem>.GetInstance().animList.Add(animData);
    return animData;
  }

  public static AnimData BezierMove(
    GameObject animObject,
    Vector3 from,
    Vector3 to,
    float time,
    float[] t_Bezier_contralRadius,
    float delayTime = 0.0f,
    AnimCallBack callBack = null,
    object[] parameter = null,
    InterpType interp = InterpType.Default,
    bool isLocal = true,
    PathType bezierMoveType = PathType.Bezier2)
  {
    return AnimSystem.BezierMove(animObject, new Vector3?(from), to, time, t_Bezier_contralRadius, RepeatType.Once, callBack, parameter, 1, delayTime, interp, isLocal, bezierMoveType);
  }

  public static AnimData BezierMove(
    GameObject animObject,
    Vector3 to,
    float time,
    RepeatType repeatType,
    float[] t_Bezier_contralRadius,
    AnimCallBack callBack = null,
    object[] parameter = null,
    InterpType interp = InterpType.Default,
    float delayTime = 0.0f,
    bool isLocal = true,
    PathType bezierMoveType = PathType.Bezier2)
  {
    Vector3 vector3 = !isLocal ? animObject.transform.position : animObject.transform.localPosition;
    return AnimSystem.BezierMove(animObject, new Vector3?(vector3), to, time, t_Bezier_contralRadius, repeatType, callBack, parameter, 1, delayTime, interp, isLocal, bezierMoveType);
  }

  public static AnimData Blink(
    GameObject animObject,
    float space,
    float time = 0.5f,
    float delayTime = 0.0f,
    bool IsIgnoreTimeScale = false,
    RepeatType repeatType = RepeatType.Once,
    int repeatCount = -1,
    AnimCallBack callBack = null,
    object[] parameter = null)
  {
    AnimData animData = new AnimData();
    animData.m_animType = AnimType.Blink;
    animData.m_animGameObejct = animObject;
    animData.m_space = space;
    animData.m_delayTime = delayTime;
    animData.m_totalTime = time;
    animData.m_repeatType = repeatType;
    animData.m_repeatCount = repeatCount;
    animData.m_callBack = callBack;
    animData.m_parameter = parameter;
    animData.m_ignoreTimeScale = IsIgnoreTimeScale;
    animData.Init();
    Singleton<AnimSystem>.GetInstance().animList.Add(animData);
    return animData;
  }

  public static AnimData ValueTo(AnimSystem.AnimParamHash l_animHash)
  {
    AnimData animData = l_animHash.GetAnimData();
    animData.Init();
    Singleton<AnimSystem>.GetInstance().animList.Add(animData);
    return animData;
  }

  public static void StopAnim(GameObject animGameObject, bool isCallBack = false)
  {
    for (int index = 0; index < Singleton<AnimSystem>.GetInstance().animList.Count; ++index)
    {
      if ((Object) Singleton<AnimSystem>.GetInstance().animList[index].m_animGameObejct == (Object) animGameObject)
      {
        AnimData anim = Singleton<AnimSystem>.GetInstance().animList[index];
        if (isCallBack)
          anim.ExecuteCallBack();
        Singleton<AnimSystem>.GetInstance().removeList.Add(anim);
      }
    }
    for (int index = 0; index < Singleton<AnimSystem>.GetInstance().removeList.Count; ++index)
      Singleton<AnimSystem>.GetInstance().animList.Remove(Singleton<AnimSystem>.GetInstance().removeList[index]);
    Singleton<AnimSystem>.GetInstance().removeList.Clear();
  }

  public static void StopAnim(AnimData animData, bool isCallBack = false)
  {
    if (!Singleton<AnimSystem>.GetInstance().animList.Contains(animData))
      return;
    if (isCallBack)
      animData.ExecuteCallBack();
    Singleton<AnimSystem>.GetInstance().animList.Remove(animData);
  }

  public static void FinishAnim(AnimData animData)
  {
    animData.m_currentTime = animData.m_totalTime;
    animData.ExecuteUpdate();
    animData.ExecuteCallBack();
    Singleton<AnimSystem>.GetInstance().animList.Remove(animData);
  }

  public static void ClearAllAnim(bool isCallBack = false)
  {
    for (int index = 0; index < Singleton<AnimSystem>.GetInstance().animList.Count; ++index)
    {
      AnimData anim = Singleton<AnimSystem>.GetInstance().animList[index];
      if (isCallBack)
        anim.ExecuteCallBack();
    }
    Singleton<AnimSystem>.GetInstance().animList.Clear();
  }

  public void Update()
  {
    for (int index = 0; index < this.animList.Count; ++index)
    {
      if (this.animList[index].ExecuteUpdate())
        this.removeList.Add(this.animList[index]);
      else if (this.animList[index].m_isDone)
      {
        AnimData anim = this.animList[index];
        anim.ExecuteCallBack();
        if (!anim.AnimReplayLogic())
          this.removeList.Add(anim);
      }
    }
    for (int index = 0; index < this.removeList.Count; ++index)
      this.animList.Remove(this.removeList[index]);
    this.removeList.Clear();
  }

  public class AnimParamHash : Dictionary<AnimParamType, object>
  {
    public AnimParamHash(params object[] l_params)
    {
      for (int index = 0; index < l_params.Length; index += 2)
        this[(AnimParamType) l_params[index]] = l_params[index + 1];
    }

    public AnimSystem.AnimParamHash SetData(params object[] l_params)
    {
      this.Clear();
      for (int index = 0; index < l_params.Length; index += 2)
        this[(AnimParamType) l_params[index]] = l_params[index + 1];
      return this;
    }

    public AnimData GetAnimData()
    {
      AnimData animData = HeapObjectPool<AnimData>.GetObject();
      foreach (KeyValuePair<AnimParamType, object> keyValuePair in (Dictionary<AnimParamType, object>) this)
      {
        switch (keyValuePair.Key)
        {
          case AnimParamType.GameObj:
            animData.m_animGameObejct = (GameObject) keyValuePair.Value;
            continue;
          case AnimParamType.FromV3:
            animData.m_fromV3 = (Vector3) keyValuePair.Value;
            continue;
          case AnimParamType.FromV2:
            animData.m_fromV2 = (Vector2) keyValuePair.Value;
            continue;
          case AnimParamType.FromFloat:
            animData.m_fromFloat = (float) keyValuePair.Value;
            continue;
          case AnimParamType.FromColor:
            animData.m_fromColor = (Color) keyValuePair.Value;
            continue;
          case AnimParamType.ToV3:
            animData.m_toV3 = (Vector3) keyValuePair.Value;
            continue;
          case AnimParamType.ToV2:
            animData.m_toV2 = (Vector2) keyValuePair.Value;
            continue;
          case AnimParamType.ToFloat:
            animData.m_toFloat = (float) keyValuePair.Value;
            continue;
          case AnimParamType.ToColor:
            animData.m_toColor = (Color) keyValuePair.Value;
            continue;
          case AnimParamType.DelayTime:
            animData.m_delayTime = (float) keyValuePair.Value;
            continue;
          case AnimParamType.AnimType:
            animData.m_animType = (AnimType) keyValuePair.Value;
            continue;
          case AnimParamType.Time:
            animData.m_totalTime = (float) keyValuePair.Value;
            continue;
          case AnimParamType.InteType:
            animData.m_interpolationType = (InterpType) keyValuePair.Value;
            continue;
          case AnimParamType.IsIgnoreTimeScale:
            animData.m_ignoreTimeScale = (bool) keyValuePair.Value;
            continue;
          case AnimParamType.PathType:
            animData.m_pathType = (PathType) keyValuePair.Value;
            continue;
          case AnimParamType.V3Control:
            animData.m_v3Contral = (Vector3[]) keyValuePair.Value;
            continue;
          case AnimParamType.floatControl:
            animData.m_floatContral = (float[]) keyValuePair.Value;
            continue;
          case AnimParamType.IsIncludeChild:
            animData.m_isChild = (bool) keyValuePair.Value;
            continue;
          case AnimParamType.IsLocal:
            animData.m_isLocal = (bool) keyValuePair.Value;
            continue;
          case AnimParamType.RepeatType:
            animData.m_repeatType = (RepeatType) keyValuePair.Value;
            continue;
          case AnimParamType.RepeatCount:
            animData.m_repeatCount = (int) keyValuePair.Value;
            continue;
          case AnimParamType.CustomMethodV3:
            animData.m_customMethodV3 = (AnimCustomMethodVector3) keyValuePair.Value;
            continue;
          case AnimParamType.CustomMethodV2:
            animData.m_customMethodV2 = (AnimCustomMethodVector2) keyValuePair.Value;
            continue;
          case AnimParamType.CustomMethodFloat:
            animData.m_customMethodFloat = (AnimCustomMethodFloat) keyValuePair.Value;
            continue;
          case AnimParamType.Space:
            animData.m_space = (float) keyValuePair.Value;
            continue;
          case AnimParamType.CallBack:
            animData.m_callBack = (AnimCallBack) keyValuePair.Value;
            continue;
          case AnimParamType.CallBackParams:
            animData.m_parameter = (object[]) keyValuePair.Value;
            continue;
          default:
            continue;
        }
      }
      return animData;
    }
  }
}
