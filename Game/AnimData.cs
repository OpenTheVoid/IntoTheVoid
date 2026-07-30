// Decompiled with JetBrains decompiler
// Type: AnimData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class AnimData
{
  public GameObject m_animGameObejct;
  public AnimType m_animType;
  public InterpType m_interpolationType;
  public PathType m_pathType;
  public RepeatType m_repeatType;
  public bool m_ignoreTimeScale;
  public float m_delayTime;
  public bool m_isDone;
  public float m_currentTime;
  public float m_totalTime;
  public int m_repeatCount = -1;
  public Quaternion m_fromQ4;
  public Quaternion m_toQ4;
  public Vector4 m_fromV4;
  public Vector4 m_toV4;
  public Vector3 m_fromV3;
  public Vector3 m_toV3;
  public Vector2 m_fromV2;
  public Vector2 m_toV2;
  public float m_fromFloat;
  public float m_toFloat;
  public Transform m_toTransform;
  public Color m_fromColor;
  public Color m_toColor;
  private List<Color> m_oldColor = new List<Color>();
  public object[] m_parameter;
  public AnimCallBack m_callBack;
  public float m_space;
  private float m_timer;
  public bool m_isChild;
  public bool m_isLocal;
  public Vector3[] m_v3Contral;
  public float[] m_floatContral;
  public AnimCustomMethodVector4 m_customMethodV4;
  public AnimCustomMethodVector3 m_customMethodV3;
  public AnimCustomMethodVector2 m_customMethodV2;
  public AnimCustomMethodFloat m_customMethodFloat;
  private RectTransform m_rectRransform;
  private Transform m_transform;
  private string gameObjectName;
  private List<Graphic> m_graphicList_Image = new List<Graphic>();
  private Color colTmp;
  private List<SpriteRenderer> m_animObjectList_Sprite = new List<SpriteRenderer>();
  private List<TextMesh> m_animObjectList_TextMeshList = new List<TextMesh>();

  public bool ExecuteUpdate()
  {
    if ((double) this.m_delayTime <= 0.0)
    {
      if (this.m_ignoreTimeScale)
        this.m_currentTime += Time.unscaledDeltaTime;
      else
        this.m_currentTime += Time.deltaTime;
    }
    else if (this.m_ignoreTimeScale)
      this.m_delayTime -= Time.unscaledDeltaTime;
    else
      this.m_delayTime -= Time.deltaTime;
    if ((double) this.m_currentTime >= (double) this.m_totalTime)
    {
      this.m_currentTime = this.m_totalTime;
      this.m_isDone = true;
    }
    try
    {
      switch (this.m_animType)
      {
        case AnimType.LocalPosition:
          this.LocalPosition();
          break;
        case AnimType.Position:
          this.Position();
          break;
        case AnimType.LocalScale:
          this.LocalScale();
          break;
        case AnimType.LocalRotate:
          this.LocalRotate();
          break;
        case AnimType.Rotate:
          this.Rotate();
          break;
        case AnimType.LocalRotation:
          this.LocalRotation();
          break;
        case AnimType.Rotation:
          this.Rotation();
          break;
        case AnimType.Color:
          this.UpdateColor();
          break;
        case AnimType.Alpha:
          this.UpdateAlpha();
          break;
        case AnimType.UGUI_Color:
          this.UguiColor();
          break;
        case AnimType.UGUI_Alpha:
          this.UguiAlpha();
          break;
        case AnimType.UGUI_AnchoredPosition:
          this.UguiPosition();
          break;
        case AnimType.UGUI_SizeDetal:
          this.SizeDelta();
          break;
        case AnimType.Custom_Vector4:
          this.CustomMethodVector4();
          break;
        case AnimType.Custom_Vector3:
          this.CustomMethodVector3();
          break;
        case AnimType.Custom_Vector2:
          this.CustomMethodVector2();
          break;
        case AnimType.Custom_Float:
          this.CustomMethodFloat();
          break;
        case AnimType.Blink:
          this.Blink();
          break;
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"AnimSystem Error ! GameObjectName: {this.gameObjectName} Exception: {ex.ToString()}");
      return true;
    }
    return false;
  }

  public void ExecuteCallBack()
  {
    try
    {
      if (this.m_callBack == null)
        return;
      this.m_callBack(this.m_parameter);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex.ToString());
    }
  }

  public bool AnimReplayLogic()
  {
    switch (this.m_repeatType)
    {
      case RepeatType.Once:
        return false;
      case RepeatType.Loop:
        this.m_isDone = false;
        this.m_currentTime = 0.0f;
        break;
      case RepeatType.PingPang:
        this.ExchangeV2();
        this.ExchangeAlpha();
        this.ExchangePos();
        this.m_isDone = false;
        this.m_currentTime = 0.0f;
        break;
    }
    bool flag;
    if (this.m_repeatCount == -1)
    {
      flag = true;
    }
    else
    {
      --this.m_repeatCount;
      flag = this.m_repeatCount > 0;
    }
    return flag;
  }

  public void ExchangeV2()
  {
    Vector2 fromV2 = this.m_fromV2;
    this.m_fromV2 = this.m_toV2;
    this.m_toV2 = fromV2;
  }

  public void ExchangePos()
  {
    Vector3 fromV3 = this.m_fromV3;
    this.m_fromV3 = this.m_toV3;
    this.m_toV3 = fromV3;
  }

  public void ExchangeAlpha()
  {
    float fromFloat = this.m_fromFloat;
    this.m_fromFloat = this.m_toFloat;
    this.m_toFloat = fromFloat;
  }

  public void Init()
  {
    this.gameObjectName = !((UnityEngine.Object) this.m_animGameObejct != (UnityEngine.Object) null) ? "customMethod" : this.m_animGameObejct.name;
    switch (this.m_animType)
    {
      case AnimType.LocalPosition:
        this.TransfromInit();
        break;
      case AnimType.Position:
        this.TransfromInit();
        break;
      case AnimType.LocalScale:
        this.TransfromInit();
        break;
      case AnimType.LocalRotate:
        this.TransfromInit();
        break;
      case AnimType.Rotate:
        this.TransfromInit();
        break;
      case AnimType.LocalRotation:
        this.TransfromInit();
        break;
      case AnimType.Rotation:
        this.TransfromInit();
        break;
      case AnimType.Color:
        this.ColorInit(this.m_isChild);
        break;
      case AnimType.Alpha:
        this.AlphaInit(this.m_isChild);
        break;
      case AnimType.UGUI_Color:
        this.UguiColorInit(this.m_isChild);
        break;
      case AnimType.UGUI_Alpha:
        this.UguiAlphaInit(this.m_isChild);
        break;
      case AnimType.UGUI_AnchoredPosition:
        this.UguiPositionInit();
        break;
      case AnimType.UGUI_SizeDetal:
        this.UguiPositionInit();
        break;
    }
    if (this.m_pathType == PathType.Line)
      return;
    this.BezierInit();
  }

  public void OnInit()
  {
  }

  public void CustomMethodFloat()
  {
    try
    {
      this.m_customMethodFloat(this.GetInterpolation(this.m_fromFloat, this.m_toFloat));
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex.ToString());
    }
  }

  public void CustomMethodVector2()
  {
    try
    {
      this.m_customMethodV2((Vector2) this.GetInterpolationV3((Vector3) this.m_fromV2, (Vector3) this.m_toV2));
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex.ToString());
    }
  }

  public void CustomMethodVector3()
  {
    try
    {
      this.m_customMethodV3(this.GetInterpolationV3(this.m_fromV3, this.m_toV3));
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex.ToString());
    }
  }

  public void CustomMethodVector4()
  {
    try
    {
      this.m_customMethodV4((Vector4) this.GetInterpolationV4(this.m_fromV4, this.m_toV4));
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex.ToString());
    }
  }

  public void BezierInit()
  {
    if (this.m_v3Contral == null)
    {
      if (this.m_floatContral != null)
      {
        this.m_v3Contral = new Vector3[3];
        this.m_v3Contral[0] = UnityEngine.Random.insideUnitSphere * this.m_floatContral[0] + this.m_fromV3;
        this.m_v3Contral[1] = UnityEngine.Random.insideUnitSphere * this.m_floatContral[1] + this.m_toV3;
        if (this.m_pathType == PathType.Bezier2)
          this.m_v3Contral[0] = UnityEngine.Random.insideUnitSphere * this.m_floatContral[0] + (this.m_fromV3 + this.m_toV3) * 0.5f;
      }
      else
        Debug.LogError((object) "bezierInit(): v3Contral && floatContral == null");
    }
    if ((double) this.m_fromV3.z != (double) this.m_toV3.z)
      return;
    this.m_v3Contral[0].z = this.m_fromV3.z;
    if (this.m_v3Contral.Length <= 1)
      return;
    this.m_v3Contral[1].z = this.m_toV3.z;
  }

  private Vector3 GetBezierInterpolationV3(Vector3 oldValue, Vector3 aimValue)
  {
    float n_time = this.m_currentTime / this.m_totalTime;
    switch (this.m_pathType)
    {
      case PathType.Bezier2:
        return this.Bezier2(oldValue, aimValue, n_time, this.m_v3Contral);
      case PathType.Bezier3:
        return this.Bezier3(oldValue, aimValue, n_time, this.m_v3Contral);
      default:
        return Vector3.zero;
    }
  }

  private Vector3 Bezier2(
    Vector3 startPos,
    Vector3 endPos,
    float n_time,
    Vector3[] v3_ControlPoint)
  {
    return (float) ((1.0 - (double) n_time) * (1.0 - (double) n_time)) * startPos + (float) (2.0 * (1.0 - (double) n_time)) * n_time * v3_ControlPoint[0] + n_time * n_time * endPos;
  }

  private Vector3 Bezier3(
    Vector3 startPos,
    Vector3 endPos,
    float n_time,
    Vector3[] t_ControlPoint)
  {
    return (float) ((1.0 - (double) n_time) * (1.0 - (double) n_time) * (1.0 - (double) n_time)) * startPos + (float) (3.0 * (1.0 - (double) n_time) * (1.0 - (double) n_time)) * n_time * t_ControlPoint[0] + (float) (3.0 * (1.0 - (double) n_time)) * n_time * n_time * t_ControlPoint[1] + n_time * n_time * n_time * endPos;
  }

  public void UguiAlphaInit(bool isChild)
  {
    this.m_graphicList_Image.Clear();
    this.m_oldColor.Clear();
    if (isChild)
    {
      Graphic[] componentsInChildren = this.m_animGameObejct.GetComponentsInChildren<Graphic>(true);
      for (int index = 0; index < componentsInChildren.Length; ++index)
      {
        if ((UnityEngine.Object) componentsInChildren[index].transform.GetComponent<Mask>() == (UnityEngine.Object) null)
        {
          this.m_graphicList_Image.Add(componentsInChildren[index]);
          this.m_oldColor.Add(componentsInChildren[index].color);
        }
      }
    }
    else
    {
      Graphic component = this.m_animGameObejct.GetComponent<Graphic>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null)
      {
        this.m_graphicList_Image.Add(component);
        this.m_oldColor.Add(component.color);
      }
    }
    this.SetUGUIAlpha(this.m_fromFloat);
  }

  private void UguiAlpha()
  {
    this.SetUGUIAlpha(this.GetInterpolation(this.m_fromFloat, this.m_toFloat));
  }

  public void SetUGUIAlpha(float a)
  {
    Color colTmp = this.colTmp;
    int index1 = 0;
    for (int index2 = 0; index2 < this.m_graphicList_Image.Count; ++index2)
    {
      Color color = this.m_oldColor[index1] with { a = a };
      this.m_graphicList_Image[index2].color = color;
      ++index1;
    }
  }

  private void UguiColor()
  {
    this.SetUGUIColor(this.GetInterpolationColor(this.m_fromColor, this.m_toColor));
  }

  public void UguiColorInit(bool isChild)
  {
    this.m_graphicList_Image.Clear();
    if (isChild)
    {
      Graphic[] componentsInChildren = this.m_animGameObejct.GetComponentsInChildren<Graphic>();
      for (int index = 0; index < componentsInChildren.Length; ++index)
      {
        if ((UnityEngine.Object) componentsInChildren[index].transform.GetComponent<Mask>() == (UnityEngine.Object) null)
          this.m_graphicList_Image.Add(componentsInChildren[index]);
      }
    }
    else
    {
      Graphic[] components = this.m_animGameObejct.GetComponents<Graphic>();
      for (int index = 0; index < components.Length; ++index)
      {
        if ((UnityEngine.Object) components[index].transform.GetComponent<Mask>() == (UnityEngine.Object) null)
          this.m_graphicList_Image.Add(components[index]);
      }
    }
    this.SetUGUIColor(this.m_fromColor);
  }

  private void SetUGUIColor(Color color)
  {
    for (int index = 0; index < this.m_graphicList_Image.Count; ++index)
      this.m_graphicList_Image[index].color = color;
  }

  private void SizeDelta()
  {
    if ((UnityEngine.Object) this.m_rectRransform == (UnityEngine.Object) null)
      Debug.LogError((object) (this.m_transform.name + "缺少RectTransform组件，不能进行sizeDelta变换！！"));
    else
      this.m_rectRransform.sizeDelta = (Vector2) this.GetInterpolationV2(this.m_fromV2, this.m_toV2);
  }

  public void UguiPositionInit()
  {
    this.m_rectRransform = this.m_animGameObejct.GetComponent<RectTransform>();
  }

  private void UguiPosition()
  {
    this.m_rectRransform.anchoredPosition3D = this.GetInterpolationV3(this.m_fromV3, this.m_toV3);
  }

  public void TransfromInit() => this.m_transform = this.m_animGameObejct.transform;

  private void Position()
  {
    if ((UnityEngine.Object) this.m_toTransform != (UnityEngine.Object) null)
      this.m_transform.position = this.GetInterpolationV3(this.m_fromV3, this.m_toTransform.position);
    else
      this.m_transform.position = this.GetInterpolationV3(this.m_fromV3, this.m_toV3);
  }

  private void LocalPosition()
  {
    this.m_transform.localPosition = this.GetInterpolationV3(this.m_fromV3, this.m_toV3);
  }

  private void LocalRotate()
  {
    this.m_transform.localEulerAngles = this.GetInterpolationV3(this.m_fromV3, this.m_toV3);
  }

  private void LocalRotation()
  {
    this.m_transform.localRotation = this.GetInterpolationQ4(this.m_fromQ4, this.m_toQ4);
  }

  private void Rotate()
  {
    this.m_transform.eulerAngles = this.GetInterpolationV3(this.m_fromV3, this.m_toV3);
  }

  private void Rotation()
  {
    this.m_transform.rotation = this.GetInterpolationQ4(this.m_fromQ4, this.m_toQ4);
  }

  private void LocalScale()
  {
    this.m_transform.localScale = this.GetInterpolationV3(this.m_fromV3, this.m_toV3);
  }

  public void AlphaInit(bool isChild)
  {
    this.m_animObjectList_Sprite.Clear();
    this.m_oldColor.Clear();
    if (isChild)
    {
      SpriteRenderer[] componentsInChildren1 = this.m_animGameObejct.GetComponentsInChildren<SpriteRenderer>();
      for (int index = 0; index < componentsInChildren1.Length; ++index)
      {
        this.m_animObjectList_Sprite.Add(componentsInChildren1[index]);
        this.m_oldColor.Add(componentsInChildren1[index].color);
      }
      TextMesh[] componentsInChildren2 = this.m_animGameObejct.GetComponentsInChildren<TextMesh>();
      for (int index = 0; index < componentsInChildren2.Length; ++index)
      {
        this.m_animObjectList_TextMeshList.Add(componentsInChildren2[index]);
        this.m_oldColor.Add(componentsInChildren2[index].color);
      }
    }
    else
    {
      SpriteRenderer component1 = this.m_animGameObejct.GetComponent<SpriteRenderer>();
      if ((UnityEngine.Object) component1 != (UnityEngine.Object) null)
      {
        this.m_animObjectList_Sprite.Add(component1);
        this.m_oldColor.Add(component1.color);
      }
      TextMesh component2 = this.m_animGameObejct.GetComponent<TextMesh>();
      if ((UnityEngine.Object) component2 != (UnityEngine.Object) null)
      {
        this.m_animObjectList_TextMeshList.Add(component2);
        this.m_oldColor.Add(component2.color);
      }
    }
    this.SetAlpha(this.m_fromFloat);
  }

  private void UpdateAlpha()
  {
    this.SetAlpha(this.GetInterpolation(this.m_fromFloat, this.m_toFloat));
  }

  public void SetAlpha(float a)
  {
    Color color1 = new Color();
    int index1 = 0;
    Color color2;
    for (int index2 = 0; index2 < this.m_animObjectList_Sprite.Count; ++index2)
    {
      color2 = this.m_oldColor[index1] with { a = a };
      this.m_animObjectList_Sprite[index2].color = color2;
      ++index1;
    }
    for (int index3 = 0; index3 < this.m_animObjectList_TextMeshList.Count; ++index3)
    {
      color2 = this.m_oldColor[index1] with { a = a };
      this.m_animObjectList_TextMeshList[index3].color = color2;
      ++index1;
    }
  }

  public void ColorInit(bool isChild)
  {
    this.m_animObjectList_Sprite.Clear();
    this.m_oldColor.Clear();
    if (isChild)
    {
      foreach (SpriteRenderer componentsInChild in this.m_animGameObejct.GetComponentsInChildren<SpriteRenderer>())
        this.m_animObjectList_Sprite.Add(componentsInChild);
    }
    else
    {
      SpriteRenderer component = this.m_animGameObejct.GetComponent<SpriteRenderer>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null)
        this.m_animObjectList_Sprite.Add(component);
    }
    this.SetColor(this.m_fromColor);
  }

  private void UpdateColor()
  {
    this.SetColor(this.GetInterpolationColor(this.m_fromColor, this.m_toColor));
  }

  public void SetColor(Color color)
  {
    for (int index = 0; index < this.m_animObjectList_Sprite.Count; ++index)
      this.m_animObjectList_Sprite[index].color = color;
  }

  private void Blink()
  {
    if ((double) this.m_timer < 0.0)
    {
      this.m_timer = this.m_space;
      this.m_animGameObejct.SetActive(!this.m_animGameObejct.activeSelf);
    }
    else
      this.m_timer -= Time.deltaTime;
  }

  private float GetInterpolation(float oldValue, float aimValue)
  {
    switch (this.m_interpolationType)
    {
      case InterpType.Default:
      case InterpType.Linear:
        return Mathf.Lerp(oldValue, aimValue, this.m_currentTime / this.m_totalTime);
      case InterpType.InBack:
        return this.InBack(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.OutBack:
        return this.OutBack(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.InOutBack:
        return this.InOutBack(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.OutInBack:
        return this.OutInBack(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.InQuad:
        return this.InQuad(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.OutQuad:
        return this.OutQuad(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.InoutQuad:
        return this.InoutQuad(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.InCubic:
        return this.InCubic(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.OutCubic:
        return this.OutCubic(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.InoutCubic:
        return this.InoutCubic(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.OutInCubic:
        return this.OutinCubic(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.InQuart:
        return this.InQuart(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.OutQuart:
        return this.OutQuart(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.InOutQuart:
        return this.InOutQuart(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.OutInQuart:
        return this.OutInQuart(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.InQuint:
        return this.InQuint(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.OutQuint:
        return this.OutQuint(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.InOutQuint:
        return this.InOutQuint(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.OutInQuint:
        return this.OutInQuint(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.InSine:
        return this.InSine(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.OutSine:
        return this.OutSine(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.InOutSine:
        return this.InOutSine(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.OutInSine:
        return this.OutInSine(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.InExpo:
        return this.InExpo(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.OutExpo:
        return this.OutExpo(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.InOutExpo:
        return this.InOutExpo(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.OutInExpo:
        return this.OutInExpo(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.OutBounce:
        return this.OutBounce(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.InBounce:
        return this.InBounce(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.InOutBounce:
        return this.InOutBounce(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      case InterpType.OutInBounce:
        return this.OutInBounce(oldValue, aimValue, this.m_currentTime, this.m_totalTime);
      default:
        return 0.0f;
    }
  }

  private Vector3 GetInterpolationV4(Vector4 oldValue, Vector4 aimValue)
  {
    Vector3 zero = Vector3.zero;
    return (Vector3) new Vector4(this.GetInterpolation(oldValue.x, aimValue.x), this.GetInterpolation(oldValue.y, aimValue.y), this.GetInterpolation(oldValue.z, aimValue.z), this.GetInterpolation(oldValue.w, aimValue.w));
  }

  private Vector3 GetInterpolationV2(Vector2 oldValue, Vector2 aimValue)
  {
    Vector2 interpolationV2 = Vector2.zero;
    interpolationV2 = this.m_pathType != PathType.Line ? (Vector2) this.GetBezierInterpolationV3((Vector3) oldValue, (Vector3) aimValue) : new Vector2(this.GetInterpolation(oldValue.x, aimValue.x), this.GetInterpolation(oldValue.y, aimValue.y));
    return (Vector3) interpolationV2;
  }

  private Vector3 GetInterpolationV3(Vector3 oldValue, Vector3 aimValue)
  {
    Vector3 interpolationV3 = Vector3.zero;
    interpolationV3 = this.m_pathType != PathType.Line ? this.GetBezierInterpolationV3(oldValue, aimValue) : new Vector3(this.GetInterpolation(oldValue.x, aimValue.x), this.GetInterpolation(oldValue.y, aimValue.y), this.GetInterpolation(oldValue.z, aimValue.z));
    return interpolationV3;
  }

  private Quaternion GetInterpolationQ4(Quaternion oldValue, Quaternion aimValue)
  {
    Quaternion interpolationQ4 = Quaternion.Euler(Vector3.zero);
    if (this.m_pathType == PathType.Line)
      interpolationQ4 = new Quaternion(this.GetInterpolation(oldValue.x, aimValue.x), this.GetInterpolation(oldValue.y, aimValue.y), this.GetInterpolation(oldValue.z, aimValue.z), this.GetInterpolation(oldValue.w, aimValue.w));
    return interpolationQ4;
  }

  private Color GetInterpolationColor(Color oldValue, Color aimValue)
  {
    return new Color(this.GetInterpolation(oldValue.r, aimValue.r), this.GetInterpolation(oldValue.g, aimValue.g), this.GetInterpolation(oldValue.b, aimValue.b), this.GetInterpolation(oldValue.a, aimValue.a));
  }

  public float InBack(float b, float to, float t, float d)
  {
    float num1 = 1.70158f;
    double num2 = (double) to - (double) b;
    t /= d;
    double num3 = (double) t;
    return (float) (num2 * num3 * (double) t * (((double) num1 + 1.0) * (double) t - (double) num1)) + b;
  }

  public float OutBack(float b, float to, float t, float d, float s = 1.70158f)
  {
    double num1 = (double) to - (double) b;
    t = (float) ((double) t / (double) d - 1.0);
    double num2 = (double) t * (double) t * (((double) s + 1.0) * (double) t + (double) s) + 1.0;
    return (float) (num1 * num2) + b;
  }

  public float InOutBack(float b, float to, float t, float d, float s = 1.70158f)
  {
    float num = to - b;
    s *= 1.525f;
    t = (float) ((double) t / (double) d * 2.0);
    if ((double) t < 1.0)
      return (float) ((double) num / 2.0 * ((double) t * (double) t * (((double) s + 1.0) * (double) t - (double) s))) + b;
    t -= 2f;
    return (float) ((double) num / 2.0 * ((double) t * (double) t * (((double) s + 1.0) * (double) t + (double) s) + 2.0)) + b;
  }

  public float OutInBack(float b, float to, float t, float d, float s = 1.70158f)
  {
    float num1 = to - b;
    if ((double) t < (double) d / 2.0)
    {
      t *= 2f;
      float num2 = num1 * 0.5f;
      t = (float) ((double) t / (double) d * 2.0);
      t = (float) ((double) t / (double) d - 1.0);
      return num2 * (float) ((double) t * (double) t * (((double) s + 1.0) * (double) t + (double) s) + 1.0) + b;
    }
    t = t * 2f - d;
    b += num1 * 0.5f;
    float num3 = num1 * 0.5f;
    if ((double) t < 1.0)
      return (float) ((double) num3 / 2.0 * ((double) t * (double) t * (((double) s + 1.0) * (double) t - (double) s))) + b;
    t -= 2f;
    return (float) ((double) num3 / 2.0 * ((double) t * (double) t * (((double) s + 1.0) * (double) t + (double) s) + 2.0)) + b;
  }

  public float InQuad(float b, float to, float t, float d)
  {
    double num = (double) to - (double) b;
    t /= d;
    return (float) (num * Math.Pow((double) t, 2.0)) + b;
  }

  public float OutQuad(float b, float to, float t, float d)
  {
    double num = (double) to - (double) b;
    t /= d;
    return (float) (-num * (double) t * ((double) t - 2.0)) + b;
  }

  public float InoutQuad(float b, float to, float t, float d)
  {
    float num = to - b;
    t = (float) ((double) t / (double) d * 2.0);
    return (double) t < 1.0 ? (float) ((double) num / 2.0 * Math.Pow((double) t, 2.0)) + b : (float) (-(double) num / 2.0 * (((double) t - 1.0) * ((double) t - 3.0) - 1.0)) + b;
  }

  public float InCubic(float b, float to, float t, float d)
  {
    double num = (double) to - (double) b;
    t /= d;
    return (float) (num * Math.Pow((double) t, 3.0)) + b;
  }

  public float OutCubic(float b, float to, float t, float d)
  {
    double num = (double) to - (double) b;
    t = (float) ((double) t / (double) d - 1.0);
    return (float) (num * (Math.Pow((double) t, 3.0) + 1.0)) + b;
  }

  public float InoutCubic(float b, float to, float t, float d)
  {
    float num = to - b;
    t = (float) ((double) t / (double) d * 2.0);
    if ((double) t < 1.0)
      return num / 2f * t * t * t + b;
    t -= 2f;
    return (float) ((double) num / 2.0 * ((double) t * (double) t * (double) t + 2.0)) + b;
  }

  public float OutinCubic(float b, float to, float t, float d)
  {
    float num = to - b;
    return (double) t < (double) d / 2.0 ? this.OutCubic(b, b + num / 2f, t * 2f, d) : this.InCubic(b + num / 2f, to, t * 2f - d, d);
  }

  public float InQuart(float b, float to, float t, float d)
  {
    double num = (double) to - (double) b;
    t /= d;
    return (float) (num * Math.Pow((double) t, 4.0)) + b;
  }

  public float OutQuart(float b, float to, float t, float d)
  {
    double num = (double) to - (double) b;
    t = (float) ((double) t / (double) d - 1.0);
    return (float) (-num * (Math.Pow((double) t, 4.0) - 1.0)) + b;
  }

  public float InOutQuart(float b, float to, float t, float d)
  {
    float num = to - b;
    t = (float) ((double) t / (double) d * 2.0);
    if ((double) t < 1.0)
      return (float) ((double) num / 2.0 * Math.Pow((double) t, 4.0)) + b;
    t -= 2f;
    return (float) (-(double) num / 2.0 * (Math.Pow((double) t, 4.0) - 2.0)) + b;
  }

  public float OutInQuart(float b, float to, float t, float d)
  {
    if ((double) t < (double) d / 2.0)
    {
      double num1 = (double) to - (double) b;
      t *= 2f;
      double num2 = num1 * 0.5;
      t = (float) ((double) t / (double) d - 1.0);
      return (float) (-num2 * (Math.Pow((double) t, 4.0) - 1.0)) + b;
    }
    float num3 = to - b;
    t = t * 2f - d;
    b += num3 * 0.5f;
    float num4 = num3 * 0.5f;
    t /= d;
    return num4 * (float) Math.Pow((double) t, 4.0) + b;
  }

  public float InQuint(float b, float to, float t, float d)
  {
    double num = (double) to - (double) b;
    t /= d;
    return (float) (num * Math.Pow((double) t, 5.0)) + b;
  }

  public float OutQuint(float b, float to, float t, float d)
  {
    double num = (double) to - (double) b;
    t = (float) ((double) t / (double) d - 1.0);
    return (float) (num * (Math.Pow((double) t, 5.0) + 1.0)) + b;
  }

  public float InOutQuint(float b, float to, float t, float d)
  {
    float num = to - b;
    t = (float) ((double) t / (double) d * 2.0);
    if ((double) t < 1.0)
      return (float) ((double) num / 2.0 * Math.Pow((double) t, 5.0)) + b;
    t -= 2f;
    return (float) ((double) num / 2.0 * (Math.Pow((double) t, 5.0) + 2.0)) + b;
  }

  public float OutInQuint(float b, float to, float t, float d)
  {
    float num1 = to - b;
    if ((double) t < (double) d / 2.0)
    {
      t *= 2f;
      float num2 = num1 * 0.5f;
      t = (float) ((double) t / (double) d - 1.0);
      return num2 * (float) (Math.Pow((double) t, 5.0) + 1.0) + b;
    }
    t = t * 2f - d;
    b += num1 * 0.5f;
    float num3 = num1 * 0.5f;
    t /= d;
    return num3 * (float) Math.Pow((double) t, 5.0) + b;
  }

  public float InSine(float b, float to, float t, float d)
  {
    float num = to - b;
    return (float) (-(double) num * Math.Cos((double) t / (double) d * (Math.PI / 2.0))) + num + b;
  }

  public float OutSine(float b, float to, float t, float d)
  {
    return (float) (((double) to - (double) b) * Math.Sin((double) t / (double) d * (Math.PI / 2.0))) + b;
  }

  public float InOutSine(float b, float to, float t, float d)
  {
    return (float) (-((double) to - (double) b) / 2.0 * (Math.Cos(Math.PI * (double) t / (double) d) - 1.0)) + b;
  }

  public float OutInSine(float b, float to, float t, float d)
  {
    float num1 = to - b;
    if ((double) t < (double) d / 2.0)
    {
      t *= 2f;
      return num1 * 0.5f * (float) Math.Sin((double) t / (double) d * (Math.PI / 2.0)) + b;
    }
    t = t * 2f - d;
    b += num1 * 0.5f;
    float num2 = num1 * 0.5f;
    return (float) (-(double) num2 * Math.Cos((double) t / (double) d * (Math.PI / 2.0))) + num2 + b;
  }

  public float InExpo(float b, float to, float t, float d)
  {
    float num = to - b;
    return (double) t == 0.0 ? b : (float) ((double) num * Math.Pow(2.0, 10.0 * ((double) t / (double) d - 1.0)) + (double) b - (double) num * (1.0 / 1000.0));
  }

  public float OutExpo(float b, float to, float t, float d)
  {
    float num = to - b;
    return (double) t == (double) d ? b + num : (float) ((double) num * (1001.0 / 1000.0) * (-Math.Pow(2.0, -10.0 * (double) t / (double) d) + 1.0)) + b;
  }

  public float InOutExpo(float b, float to, float t, float d)
  {
    float num = to - b;
    if ((double) t == 0.0)
      return b;
    if ((double) t == (double) d)
      return b + num;
    t = (float) ((double) t / (double) d * 2.0);
    if ((double) t < 1.0)
      return (float) ((double) num / 2.0 * Math.Pow(2.0, 10.0 * ((double) t - 1.0)) + (double) b - (double) num * 0.00050000002374872565);
    --t;
    return (float) ((double) num / 2.0 * 1.0005 * (-Math.Pow(2.0, -10.0 * (double) t) + 2.0)) + b;
  }

  public float OutInExpo(float b, float to, float t, float d)
  {
    float num1 = to - b;
    if ((double) t < (double) d / 2.0)
    {
      t *= 2f;
      float num2 = num1 * 0.5f;
      return (double) t == (double) d ? b + num2 : (float) ((double) num2 * (1001.0 / 1000.0) * (-Math.Pow(2.0, -10.0 * (double) t / (double) d) + 1.0)) + b;
    }
    t = t * 2f - d;
    b += num1 * 0.5f;
    float num3 = num1 * 0.5f;
    return (double) t == 0.0 ? b : (float) ((double) num3 * Math.Pow(2.0, 10.0 * ((double) t / (double) d - 1.0)) + (double) b - (double) num3 * (1.0 / 1000.0));
  }

  public float OutBounce(float b, float to, float t, float d)
  {
    float num = to - b;
    t /= d;
    if ((double) t < 4.0 / 11.0)
      return num * (121f / 16f * t * t) + b;
    if ((double) t < 8.0 / 11.0)
    {
      t -= 0.545454562f;
      return num * (float) (121.0 / 16.0 * (double) t * (double) t + 0.75) + b;
    }
    if ((double) t < 10.0 / 11.0)
    {
      t -= 0.8181818f;
      return num * (float) (121.0 / 16.0 * (double) t * (double) t + 15.0 / 16.0) + b;
    }
    t -= 0.954545438f;
    return num * (float) (121.0 / 16.0 * (double) t * (double) t + 63.0 / 64.0) + b;
  }

  public float InBounce(float b, float to, float t, float d)
  {
    return to - b - this.OutBounce(0.0f, to, d - t, d) + b;
  }

  public float InOutBounce(float b, float to, float t, float d)
  {
    float num = to - b;
    return (double) t < (double) d / 2.0 ? this.InBounce(0.0f, to, t * 2f, d) * 0.5f + b : (float) ((double) this.OutBounce(0.0f, to, t * 2f - d, d) * 0.5 + (double) num * 0.5) + b;
  }

  public float OutInBounce(float b, float to, float t, float d)
  {
    float num = to - b;
    return (double) t < (double) d / 2.0 ? this.OutBounce(b, b + num / 2f, t * 2f, d) : this.InBounce(b + num / 2f, to, t * 2f - d, d);
  }

  public void ShowDebug()
  {
    AnimData animData = new AnimData();
    FieldInfo[] fields = animData.GetType().GetFields();
    for (int index = 0; index < fields.Length; ++index)
    {
      if (fields[index].GetValue((object) this) == null && fields[index].GetValue((object) animData) != null || fields[index].GetValue((object) this) != null && fields[index].GetValue((object) animData) == null || fields[index].GetValue((object) this) != null && !fields[index].GetValue((object) this).Equals(fields[index].GetValue((object) animData)))
        Debug.Log((object) $" {fields[index].Name} is not equal ! this value : {fields[index].GetValue((object) this)?.ToString()} data Value :{fields[index].GetValue((object) animData)?.ToString()}");
    }
  }
}
