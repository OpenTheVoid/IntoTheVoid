// Decompiled with JetBrains decompiler
// Type: Guirao.UltimateTextDamage.UltimateTextDamageManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPSData;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

using Utility = GameFramework.Utility;

#nullable disable
namespace Guirao.UltimateTextDamage;

public class UltimateTextDamageManager : MonoBehaviour
{
  private SpatialOptimizationFactory _spatialFactory;
  public bool overlaping = true;
  public float offsetUnits = 150f;
  public float damping = 20f;
  public bool dynamicAntiOverlap;
  public List<TextDamageType> textcritTypes;
  public List<TextDamageType> textTypes;
  public List<TextDamageType> dotTextTypes;
  private IUITextDamageCanvas _defaultCanvas;
  private IUITextDamageCanvas _critCanvas;
  private IUITextDamageCanvas _dotCanvas;
  private List<UITextDamage> m_instancesInScreen;
  private float _screenFactor;
  private float _damageTextSize;
  private DamageTextMergeType _mergeType;
  private List<GameSettingManager.GameSettingFieldObserver> _observers;
  private Queue<UIText> _uiTexts;
  private int _queueCount;
  private const int FrameLimit = 100;
  private readonly Dictionary<(int hash, int counter), (UIText text, float timer)> _mergeCache = new Dictionary<(int, int), (UIText, float)>();
  private const float MergeWindow = 0.1f;
  private int _keyCounter;
  private static readonly float MinDis = GameConfigUtilities.DamageScale[0];
  private static readonly float MaxDis = GameConfigUtilities.DamageScale[1];
  private static readonly float MaxScale = GameConfigUtilities.DamageScale[2];
  private static readonly float MinScale = GameConfigUtilities.DamageScale[3];

  public Camera MainCamera { get; set; }

  public static UltimateTextDamageManager instance { get; private set; }

  public static void ShowOrHide(bool show)
  {
    if ((UnityEngine.Object) UltimateTextDamageManager.instance == (UnityEngine.Object) null || (UnityEngine.Object) UltimateTextDamageManager.instance.gameObject == (UnityEngine.Object) null)
      return;
    UltimateTextDamageManager.instance.gameObject.UICustomActive(show);
  }

  private void Awake()
  {
    if ((UnityEngine.Object) UltimateTextDamageManager.instance != (UnityEngine.Object) null)
      LogManager.LogError("Found more than one UltimateTextDamageManager in the scence");
    UltimateTextDamageManager.instance = this;
    this._spatialFactory = new SpatialOptimizationFactory();
  }

  public static UltimateTextDamageManager GetInstance() => UltimateTextDamageManager.instance;

  public void Init()
  {
    this._uiTexts = new Queue<UIText>();
    this.m_instancesInScreen = IPool<UITextDamage>.Get();
    this._defaultCanvas = (IUITextDamageCanvas) new DefaultCanvas();
    this._dotCanvas = (IUITextDamageCanvas) new DotCanvas();
    this._critCanvas = (IUITextDamageCanvas) new CritCanvas();
    this.InitCamera();
    this._defaultCanvas.InitCamera(this.MainCamera);
    this._dotCanvas.InitCamera(this.MainCamera);
    this._critCanvas.InitCamera(this.MainCamera);
    this._defaultCanvas.InitCanvas(this.transform);
    this._dotCanvas.InitCanvas(this.transform);
    this._critCanvas.InitCanvas(this.transform);
    this._defaultCanvas.InitTextDamageType(this.textTypes);
    this._dotCanvas.InitTextDamageType(this.dotTextTypes);
    this._critCanvas.InitTextDamageType(this.textcritTypes);
    if (this._observers == null)
      this._observers = IPool<GameSettingManager.GameSettingFieldObserver>.Get();
    this._observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.GamePlay, 2, (Action<object>) (value => this.SetDamageTextSize((DamageSizeType) value))));
    this._observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.GamePlay, 3, (Action<object>) (value => this._mergeType = (DamageTextMergeType) value)));
  }

  private void InitCamera() => this.MainCamera = Camera.main;

  public void ExitProcedure()
  {
    this._spatialFactory.ClearAllCaches();
    if (this.m_instancesInScreen != null)
    {
      IPool<UITextDamage>.Release(this.m_instancesInScreen);
      this.m_instancesInScreen = (List<UITextDamage>) null;
    }
    this._critCanvas = (IUITextDamageCanvas) null;
    this._defaultCanvas = (IUITextDamageCanvas) null;
    this._dotCanvas = (IUITextDamageCanvas) null;
    this.textTypes?.Clear();
    this.textTypes = (List<TextDamageType>) null;
    this.dotTextTypes?.Clear();
    this.dotTextTypes = (List<TextDamageType>) null;
    this.textcritTypes?.Clear();
    this.textcritTypes = (List<TextDamageType>) null;
    if (this._observers == null)
      return;
    foreach (GameSettingManager.GameSettingFieldObserver observer in this._observers)
      observer?.Release();
    IPool<GameSettingManager.GameSettingFieldObserver>.Release(this._observers);
    this._observers = (List<GameSettingManager.GameSettingFieldObserver>) null;
  }

  public static void ShowOnce(Vector3 textPos, float damageValue, string color, string key = "default")
  {
    UltimateTextDamageManager.instance._ShowOnceHelper(textPos, damageValue, color, key);
  }

  public static void ShowOnceScore(Vector3 textPos, float damageValue, string key = "default")
  {
    UltimateTextDamageManager.instance._ShowOnceScore(textPos, damageValue, key);
  }

  public static void TakeDamage(
    Vector3 textPos,
    float damageValue,
    string key,
    DamageProcessInfo damageProcessInfo)
  {
    UltimateTextDamageManager.instance._TakeDamage(textPos, damageValue, key, damageProcessInfo);
  }

  public static void Add(string text, Vector3 position)
  {
    UltimateTextDamageManager.instance.ShowUIText(UIText.Default(text, position));
  }

  private void _ShowOnceHelper(
    Vector3 textPos,
    float damageValue,
    string color,
    string key = "default",
    Func<DamageTextData, DamageTextData> processData = null)
  {
    if (textPos == Vector3.positiveInfinity || string.IsNullOrEmpty(key))
      return;
    string str = damageValue.ToString("F0");
    if (Mathf.Approximately(this._damageTextSize, 0.0f))
      return;
    float dis = Vector3.Distance(UltimateTextDamageManager.instance.MainCamera.transform.position, textPos);
    if (!string.IsNullOrEmpty(color))
      str = GameFramework.Utility.Text.Format<string, string>("<color={0}>{1}</color>", color, str);
    DamageTextData damageTextData = new DamageTextData()
    {
      DamageValue = str,
      Position = textPos,
      Size = this._damageTextSize * UltimateTextDamageManager.DistanceScale(dis),
      Key = key
    };
    if (processData != null)
      damageTextData = processData(damageTextData);
    this.ShowUIText(damageTextData.ToUIText());
  }

  private void _ShowOnceScore(Vector3 textPos, float score, string key)
  {
    this._ShowOnceHelper(textPos, score, "", key, new Func<DamageTextData, DamageTextData>(Foo));

    DamageTextData Foo(DamageTextData data)
    {
      data.DamageValue = (double) score > 0.0 ? "+" + data.DamageValue : data.DamageValue;
      return data;
    }
  }

  private void _TakeDamage(
    Vector3 textPos,
    float damageValue,
    string key,
    DamageProcessInfo damageProcessInfo)
  {
    if (textPos == Vector3.positiveInfinity || string.IsNullOrEmpty(key) || damageProcessInfo == null)
      return;
    this.SetDamageInfo(damageValue.ToString("F0"), textPos, key, damageProcessInfo);
  }

  private void UpdateUIText()
  {
    var list = IPool<(int, int)>.Get();
    list.AddRange((IEnumerable<(int, int)>) this._mergeCache.Keys);
    foreach ((int, int) key in list)
    {
      (UIText text, float timer) tuple = this._mergeCache[key];
      UIText text = tuple.text;
      float num = tuple.timer - Time.deltaTime;
      if ((double) num <= 0.0)
      {
        ++this._queueCount;
        this._uiTexts.Enqueue(text);
        this._mergeCache.Remove(key);
      }
      else
        this._mergeCache[key] = (text, num);
    }
    IPool<(int, int)>.Release(list);
    int num1 = this._queueCount > 100 ? 100 : this._queueCount;
    this._queueCount -= num1;
    this._spatialFactory.ClearAllCaches();
    for (int index = 0; index < num1 && this._uiTexts.Count != 0; ++index)
      this.InternalShowUIText(this._uiTexts.Dequeue());
  }

  private bool CanMergeWith(UIText text)
  {
    switch (this._mergeType)
    {
      case DamageTextMergeType.MergeAll:
        return true;
      case DamageTextMergeType.MergeDot:
        return text.IsDot;
      case DamageTextMergeType.DontMerge:
        return false;
      default:
        LogManager.LogError($"UltimateTextDamageManager: 合并跳字，未实现类型{this._mergeType}");
        return true;
    }
  }

  private void ShowUIText(UIText uiText)
  {
    if (!Util.IsPossiblyVisible(Singleton<CameraManager>.instance.MainCamera, uiText.TargetPos, 1.2f))
      return;
    if ((double) uiText.RawValue != 0.0)
    {
      bool flag = false;
      if (this._mergeCache.Count > 1)
      {
        var list = IPool<KeyValuePair<(int, int), (UIText, float)>>.Get();
        list.AddRange((IEnumerable<KeyValuePair<(int, int), (UIText, float)>>) this._mergeCache);
        foreach (KeyValuePair<(int, int), (UIText, float)> keyValuePair in list)
        {
          if (this.CanMergeWith(keyValuePair.Value.Item1) && keyValuePair.Value.Item1.CanMergeWith(uiText))
          {
            UIText uiText1 = keyValuePair.Value.Item1.MergeWith(uiText);
            this._mergeCache[keyValuePair.Key] = (uiText1, 0.1f);
            flag = true;
            break;
          }
        }
        IPool<KeyValuePair<(int, int), (UIText, float)>>.Release(list);
      }
      if (flag)
        return;
      this._mergeCache.Add((uiText.KeyHashCode, ++this._keyCounter), (uiText, 0.1f));
    }
    else
    {
      ++this._queueCount;
      this._uiTexts.Enqueue(uiText);
    }
  }

  public Vector2 GetOptimizedUIPosition(
    RectTransform parentRect,
    float offset,
    Vector3 worldPos,
    Camera camera)
  {
    return this._spatialFactory.GetOptimizedUIPosition(worldPos, offset, this.MainCamera, camera, parentRect);
  }

  public Vector3 GetScreenPosition(Vector3 worldPos)
  {
    return this._spatialFactory.GetCachedScreenPos(worldPos, this.MainCamera);
  }

  private void InternalShowUIText(UIText uiText)
  {
    IUITextDamageCanvas canvasGroupByKey = this.GetCanvasGroupByKey(uiText.Key);
    Vector3 targetPos1 = uiText.TargetPos;
    Vector3 overlappingPosition = this._spatialFactory.FindNonOverlappingPosition(this.MainCamera.WorldToScreenPoint(targetPos1));
    float z = Vector3.Distance(this.MainCamera.transform.position, targetPos1);
    Vector3 worldPoint = this.MainCamera.ScreenToWorldPoint(new Vector3(overlappingPosition.x, overlappingPosition.y, z));
    string text = uiText.Text;
    Vector3 targetPos2 = worldPoint;
    string key = uiText.Key;
    double size = (double) uiText.Size;
    UITextDamage uiTextDamage = canvasGroupByKey.ShowUIText(text, targetPos2, key, (float) size);
    this._spatialFactory.AddToSpatialGrid(overlappingPosition);
    this.m_instancesInScreen.Add(uiTextDamage);
  }

  public IUITextDamageCanvas GetCanvasGroupByKey(string key)
  {
    UITextDamageCanvasBase.CanvasType canvasType;
    if (UITextDamageCanvasBase.Dictionary.TryGetValue(key, out canvasType))
    {
      switch (canvasType)
      {
        case UITextDamageCanvasBase.CanvasType.Default:
          return this._defaultCanvas;
        case UITextDamageCanvasBase.CanvasType.Crit:
          return this._critCanvas;
        case UITextDamageCanvasBase.CanvasType.Dot:
          return this._dotCanvas;
        default:
          return this._defaultCanvas;
      }
    }
    else
    {
      LogManager.LogError("未实现跳字类型" + key);
      return this._defaultCanvas;
    }
  }

  private void LateUpdate()
  {
    this.UpdateUIText();
    this.UpdateTextOffset();
    this.UpdateActiveUITextPositionsWithJobs();
  }

  private void UpdateActiveUITextPositionsWithJobs()
  {
    if (this.m_instancesInScreen == null || this.m_instancesInScreen.Count == 0 || (UnityEngine.Object) this.MainCamera == (UnityEngine.Object) null)
      return;
    int count = this.m_instancesInScreen.Count;
    NativeArray<float3> nativeArray1 = new NativeArray<float3>(count, Allocator.TempJob);
    NativeArray<float> nativeArray2 = new NativeArray<float>(count, Allocator.TempJob);
    NativeArray<float2> nativeArray3 = new NativeArray<float2>(count, Allocator.TempJob);
    NativeArray<bool> nativeArray4 = new NativeArray<bool>(count, Allocator.TempJob);
    for (int index = 0; index < count; ++index)
    {
      UITextDamage uiTextDamage = this.m_instancesInScreen[index];
      nativeArray1[index] = (float3) uiTextDamage.worldPos;
      nativeArray2[index] = uiTextDamage.Offset;
    }
    float4x4 float4x4 = math.mul((float4x4) this.MainCamera.projectionMatrix, (float4x4) this.MainCamera.worldToCameraMatrix);
    float2 float2 = new float2((float) Screen.width, (float) Screen.height);
    IJobParallelForExtensions.Schedule<UltimateTextDamageManager.ComputeScreenPointsJob>(new UltimateTextDamageManager.ComputeScreenPointsJob()
    {
      worldPositions = nativeArray1,
      offsets = nativeArray2,
      viewProj = float4x4,
      screenSize = float2,
      outScreenPoints = nativeArray3,
      visibleFlags = nativeArray4
    }, count, 64 /*0x40*/).Complete();
    if (this.dynamicAntiOverlap)
      this._spatialFactory.ClearSpatialGrid();
    for (int index = 0; index < count; ++index)
    {
      UITextDamage uiTextDamage = this.m_instancesInScreen[index];
      RectTransform parent = uiTextDamage.transform.parent as RectTransform;
      if (!((UnityEngine.Object) parent == (UnityEngine.Object) null) && !((UnityEngine.Object) uiTextDamage.RectTransform == (UnityEngine.Object) null))
      {
        if (!nativeArray4[index])
        {
          uiTextDamage.gameObject.UICustomActive(false);
        }
        else
        {
          uiTextDamage.gameObject.UICustomActive(true);
          Vector2 vector2 = (Vector2) nativeArray3[index];
          Vector2 screenPoint;
          if (this.dynamicAntiOverlap)
          {
            Vector3 overlappingPosition = this._spatialFactory.FindNonOverlappingPosition(new Vector3(vector2.x, vector2.y, 0.0f));
            this._spatialFactory.AddToSpatialGrid(overlappingPosition);
            screenPoint = new Vector2(overlappingPosition.x, overlappingPosition.y);
          }
          else
            screenPoint = vector2;
          Vector2 localPoint;
          RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screenPoint, uiTextDamage.Canvas.renderMode == RenderMode.ScreenSpaceOverlay ? (Camera) null : uiTextDamage.Canvas.worldCamera, out localPoint);
          uiTextDamage.RectTransform.anchoredPosition = localPoint;
        }
      }
    }
    nativeArray1.Dispose();
    nativeArray2.Dispose();
    nativeArray3.Dispose();
    nativeArray4.Dispose();
  }

  private void UpdateTextOffset()
  {
    if (this.overlaping || this.m_instancesInScreen == null)
      return;
    int count = this.m_instancesInScreen.Count;
    for (int index = 0; index < this.m_instancesInScreen.Count; ++index)
    {
      UITextDamage uiTextDamage = this.m_instancesInScreen[index];
      uiTextDamage.Offset = Mathf.Lerp(uiTextDamage.Offset, (float) count * this.offsetUnits, Time.deltaTime * this.damping);
      --count;
    }
  }

  public void Label_eventOnEnd(UITextDamage obj)
  {
    if (!this.m_instancesInScreen.Contains(obj))
      return;
    this.m_instancesInScreen.Remove(obj);
  }

  private void SetDamageTextSize(DamageSizeType sizeType)
  {
    float num = 0.8f;
    switch (sizeType)
    {
      case DamageSizeType.Close:
        num = 0.0f;
        break;
      case DamageSizeType.Small:
        num = 0.4f;
        break;
      case DamageSizeType.Middle:
        num = 0.6f;
        break;
      case DamageSizeType.Big:
        num = 0.8f;
        break;
      case DamageSizeType.Max:
        num = 1f;
        break;
    }
    this._damageTextSize = num;
  }

  private void SetDamageInfo(
    string damageText,
    Vector3 pos,
    string key,
    DamageProcessInfo damageProcessInfo)
  {
    if (Mathf.Approximately(this._damageTextSize, 0.0f))
      return;
    float dis = Vector3.Distance(UltimateTextDamageManager.instance.MainCamera.transform.position, pos);
    this.ShowUIText(new DamageTextData()
    {
      DamageValue = damageText,
      RawValue = float.Parse(damageText),
      Position = pos,
      Size = (this._damageTextSize * UltimateTextDamageManager.DistanceScale(dis)),
      Key = key,
      IsDot = damageProcessInfo.IsDot,
      DontMergeText = damageProcessInfo.HasFlag(DamagePerformanceFlag.DontMergeText)
    }.ToUIText());
  }

  private static float DistanceScale(float dis)
  {
    return (double) dis < (double) UltimateTextDamageManager.MaxDis ? ((double) dis > (double) UltimateTextDamageManager.MinDis ? (float) Math.Round((double) (UltimateTextDamageManager.MinScale + (float) (((double) UltimateTextDamageManager.MaxDis - (double) dis) / (double) UltimateTextDamageManager.MaxDis * ((double) UltimateTextDamageManager.MaxScale - (double) UltimateTextDamageManager.MinScale))), 2) : UltimateTextDamageManager.MaxScale) : UltimateTextDamageManager.MinScale;
  }

  [BurstCompile]
  private struct ComputeScreenPointsJob : IJobParallelFor
  {
    [ReadOnly]
    public NativeArray<float3> worldPositions;
    [ReadOnly]
    public NativeArray<float> offsets;
    [ReadOnly]
    public float4x4 viewProj;
    [ReadOnly]
    public float2 screenSize;
    public NativeArray<float2> outScreenPoints;
    public NativeArray<bool> visibleFlags;

    public void Execute(int index)
    {
      float4 float4 = math.mul(this.viewProj, new float4(this.worldPositions[index], 1f));
      if ((double) float4.w <= 0.0)
      {
        this.visibleFlags[index] = false;
        this.outScreenPoints[index] = float2.zero;
      }
      else
      {
        float2 float2_1 = new float2(float4.x / float4.w, float4.y / float4.w);
        bool flag = (double) math.abs(float2_1.x) <= 1.0 && (double) math.abs(float2_1.y) <= 1.0;
        this.visibleFlags[index] = flag;
        float2 float2_2 = (float2_1 * 0.5f + 0.5f) * this.screenSize;
        float2_2.y += this.offsets[index];
        this.outScreenPoints[index] = float2_2;
      }
    }
  }
}
