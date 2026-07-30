// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CommonNavigationLine
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using Pathfinding;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[RequireComponent(typeof (LineRenderer))]
public class CommonNavigationLine : MonoBehaviour
{
  public float offset = 0.2f;
  [Range(0.0f, 1f)]
  public float behindFadeAlpha = 0.38f;
  public float fadeMinMove = 0.5f;
  public float fadeUpdateInterval = 1f;
  public bool autoRefresh;
  public float lineRefreshTime = 3f;
  protected LineRenderer line;
  private Seeker seeker;
  private SimpleSmoothModifier _modifier;
  private Gradient _gradientCache;
  private GradientColorKey[] _colorKeysCache;
  private GradientAlphaKey[] _alphaKeysCache;
  private List<Vector3> _pathPositions;
  private float[] _cumulativeLengths;
  private float _totalLengthCached;
  private int _lastSegmentIdx;
  private Vector3 _lastPlayerPos;
  private float _nextFadeUpdateTime;
  private CoroutineHandle timer;
  protected Vector3 _targetPos;

  private void Awake()
  {
    this.line = this.gameObject.SafeAddComponent<LineRenderer>();
    this.seeker = this.gameObject.SafeAddComponent<Seeker>();
    this._modifier = this.gameObject.SafeAddComponent<SimpleSmoothModifier>();
    this._gradientCache = new Gradient();
    Gradient colorGradient = this.line.colorGradient;
    if (colorGradient != null && colorGradient.colorKeys != null && colorGradient.colorKeys.Length != 0)
    {
      this._colorKeysCache = new GradientColorKey[colorGradient.colorKeys.Length];
      for (int index = 0; index < this._colorKeysCache.Length; ++index)
        this._colorKeysCache[index] = colorGradient.colorKeys[index];
    }
    else
    {
      this._colorKeysCache = new GradientColorKey[2];
      this._colorKeysCache[0] = new GradientColorKey(this.line.startColor, 0.0f);
      this._colorKeysCache[1] = new GradientColorKey(this.line.endColor, 1f);
    }
    this._alphaKeysCache = new GradientAlphaKey[4];
    this._alphaKeysCache[0] = new GradientAlphaKey(this.behindFadeAlpha, 0.0f);
    this._alphaKeysCache[1] = new GradientAlphaKey(this.behindFadeAlpha, 0.0f);
    this._alphaKeysCache[2] = new GradientAlphaKey(1f, 1f);
    this._alphaKeysCache[3] = new GradientAlphaKey(1f, 1f);
    this._pathPositions = new List<Vector3>(16 /*0x10*/);
    this._lastSegmentIdx = 1;
    this._lastPlayerPos = Vector3.positiveInfinity;
    this._nextFadeUpdateTime = 0.0f;
  }

  private void OnEnable()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("EnterRoom", new Action<int>(this.RefreshLine));
  }

  private void OnDisable()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("EnterRoom", new Action<int>(this.RefreshLine));
  }

  protected virtual void OnDestroy() => Timing.KillCoroutines(this.timer);

  public virtual void StartDrawLine(Vector3 targetPos)
  {
    this._targetPos = targetPos;
    Timing.KillCoroutines(this.timer);
    if (this.autoRefresh)
      this.timer = Timing.CallPeriodicallyUpdate(this.lineRefreshTime, new Action(this.RefreshLine), true);
    else
      this.RefreshLine();
  }

  public virtual void ExitDrawLine()
  {
    Timing.KillCoroutines(this.timer);
    this.line.enabled = false;
  }

  public virtual void RefreshLine(int roomID) => this.RefreshLine();

  public virtual void RefreshLine() => this.CalculationPath(this._targetPos);

  private void CalculationPath(Vector3 targetPos)
  {
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    if (character == null || (UnityEngine.Object) character.beObject == (UnityEngine.Object) null || !(bool) (UnityEngine.Object) AstarPath.active)
      return;
    Vector3 position1 = character.beObject.transform.position;
    NNInfo nearest = AstarPath.active.GetNearest(position1);
    Vector3 position2 = nearest.position;
    if (nearest.node == null)
      return;
    targetPos = targetPos.AstarPosFixed(false);
    this.seeker.CancelCurrentPathRequest(true);
    // ISSUE: method pointer
    this.seeker.StartPath(position2, targetPos, new Pathfinding.OnPathDelegate(this.OnPathDelegate));
  }

  private void OnPathDelegate(Path path)
  {
    if (path.error || path.path == null || path.path.Count == 0 || path.vectorPath == null || path.vectorPath.Count == 0)
      return;
    ((MonoModifier) this._modifier).Apply(path);
    this.StartDraw(path);
  }

  private void StartDraw(Path path)
  {
    this.line.enabled = true;
    List<Vector3> vectorPath = path.vectorPath;
    int count = vectorPath.Count;
    this.line.positionCount = count;
    if (count == 0)
      return;
    float num = 0.0f;
    Vector3 vector3_1 = vectorPath[0] + new Vector3(0.0f, this.offset, 0.0f);
    this.line.SetPosition(0, vector3_1);
    this._pathPositions.Clear();
    if (this._cumulativeLengths == null || this._cumulativeLengths.Length != count)
      this._cumulativeLengths = new float[count];
    this._cumulativeLengths[0] = 0.0f;
    this._pathPositions.Add(vector3_1);
    for (int index = 1; index < count; ++index)
    {
      Vector3 vector3_2 = vectorPath[index] + new Vector3(0.0f, this.offset, 0.0f);
      num += Vector3.Distance(vector3_1, vector3_2);
      this.line.SetPosition(index, vector3_2);
      this._cumulativeLengths[index] = num;
      this._pathPositions.Add(vector3_2);
      vector3_1 = vector3_2;
    }
    this._totalLengthCached = num;
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    if (character == null || !((UnityEngine.Object) character.beObject != (UnityEngine.Object) null))
      return;
    this.UpdateFadeByPlayerPosition(character.beObject.transform.position + new Vector3(0.0f, this.offset, 0.0f));
  }

  protected virtual void Update()
  {
    if (!this.line.enabled || this._pathPositions == null || this._pathPositions.Count < 2)
      return;
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    if (character == null || (UnityEngine.Object) character.beObject == (UnityEngine.Object) null)
      return;
    Vector3 player = character.beObject.transform.position + new Vector3(0.0f, this.offset, 0.0f);
    if ((double) this.fadeUpdateInterval > 0.0 && (double) Time.time < (double) this._nextFadeUpdateTime || !float.IsPositiveInfinity(this._lastPlayerPos.x) && (double) (player - this._lastPlayerPos).sqrMagnitude < (double) this.fadeMinMove * (double) this.fadeMinMove)
      return;
    this._lastPlayerPos = player;
    if ((double) this.fadeUpdateInterval > 0.0)
      this._nextFadeUpdateTime = Time.time + this.fadeUpdateInterval;
    this.UpdateFadeByPlayerPosition(player);
  }

  private void UpdateFadeByPlayerPosition(Vector3 player)
  {
    int count = this._pathPositions.Count;
    int num1 = 8;
    int num2 = Mathf.Max(1, this._lastSegmentIdx - num1);
    int num3 = Mathf.Min(count - 1, this._lastSegmentIdx + num1);
    float num4 = float.MaxValue;
    float num5 = 0.0f;
    int num6 = this._lastSegmentIdx;
    for (int index = num2; index <= num3; ++index)
    {
      Vector3 pathPosition = this._pathPositions[index - 1];
      Vector3 rhs = this._pathPositions[index] - pathPosition;
      float sqrMagnitude1 = rhs.sqrMagnitude;
      if ((double) sqrMagnitude1 >= 9.9999999747524271E-07)
      {
        float num7 = Mathf.Clamp01(Vector3.Dot(player - pathPosition, rhs) / sqrMagnitude1);
        Vector3 vector3_1 = pathPosition + rhs * num7;
        Vector3 vector3_2 = player - vector3_1;
        float sqrMagnitude2 = vector3_2.sqrMagnitude;
        if ((double) sqrMagnitude2 < (double) num4)
        {
          num4 = sqrMagnitude2;
          num6 = index;
          double cumulativeLength = (double) this._cumulativeLengths[index - 1];
          vector3_2 = vector3_1 - pathPosition;
          double num8 = (double) Mathf.Sqrt(vector3_2.sqrMagnitude);
          num5 = (float) (cumulativeLength + num8);
        }
      }
    }
    this._lastSegmentIdx = num6;
    float num9 = (double) this._totalLengthCached > 9.9999999747524271E-07 ? Mathf.Clamp01(num5 / this._totalLengthCached) : 0.0f;
    float num10 = Mathf.Clamp01(this.behindFadeAlpha);
    float num11 = Mathf.Min(0.02f, Mathf.Abs(1f - num9) * 0.02f);
    float num12 = Mathf.Clamp01(Mathf.Min(1f, num9 + num11));
    this._alphaKeysCache[0].alpha = num10;
    this._alphaKeysCache[0].time = 0.0f;
    this._alphaKeysCache[1].alpha = num10;
    this._alphaKeysCache[1].time = num9;
    this._alphaKeysCache[2].alpha = 1f;
    this._alphaKeysCache[2].time = num12;
    this._alphaKeysCache[3].alpha = 1f;
    this._alphaKeysCache[3].time = 1f;
    this._gradientCache.SetKeys(this._colorKeysCache, this._alphaKeysCache);
    this.line.colorGradient = this._gradientCache;
  }
}
