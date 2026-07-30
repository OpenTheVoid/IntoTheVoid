// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.NavigationLineRenderer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System.Collections.Generic;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

internal class NavigationLineRenderer
{
  private readonly string _navigationResPath = "LevelDesign/Map/DrawPath/Resources/PathIndicator";
  private readonly Dictionary<TrackType, NavigationLineRenderer.NavigationInstance> _instances = new Dictionary<TrackType, NavigationLineRenderer.NavigationInstance>();
  private readonly List<TrackType> _typesToRemoveCache = new List<TrackType>();
  private CoroutineHandle _exitCheckCoroutine;
  private bool _isCheckingExit;

  public void Init() => this._isCheckingExit = false;

  public void UnInit()
  {
    this.StopExitCheck();
    this.StopAll();
  }

  public void StartNavigation(
    TrackType trackType,
    BeUnit targetUnit,
    INavigationExitStrategy exitStrategy,
    NavigationVisualParams visualParams)
  {
    if ((Object) targetUnit?.beObject == (Object) null)
      return;
    if (this._instances.ContainsKey(trackType))
      this.StopNavigation(trackType);
    Vector3 targetPos = targetUnit.beObject.transform.position;
    if (exitStrategy is DistanceExitStrategy distanceExitStrategy)
      distanceExitStrategy.SetTargetUnit(targetUnit);
    exitStrategy?.Initialize();
    NavigationLineRenderer.NavigationInstance instance = new NavigationLineRenderer.NavigationInstance()
    {
      TrackType = trackType,
      TargetUnit = targetUnit,
      TargetPos = targetPos,
      ExitStrategy = exitStrategy,
      VisualParams = visualParams
    };
    instance.EntityData = EntityExtension.ShowCommonEntity(this._navigationResPath, (TPSFramework.CreateBeObjectSuccessCallback) (beObject =>
    {
      Transform transform = beObject.transform.Find("LineRenderer");
      if (!((Object) transform != (Object) null))
        return;
      instance.PathIndicator = transform.GetComponent<TrackNavigationLine>();
      if (!((Object) instance.PathIndicator != (Object) null))
        return;
      instance.PathIndicator.SetTargetUnit(targetUnit);
      instance.PathIndicator.ApplyVisualParams(visualParams);
      instance.PathIndicator.StartDrawLine(targetPos);
    }));
    this._instances[trackType] = instance;
    if (this._isCheckingExit)
      return;
    this.StartExitCheck();
  }

  public void StopNavigation(TrackType trackType)
  {
    NavigationLineRenderer.NavigationInstance navigationInstance;
    if (!this._instances.TryGetValue(trackType, out navigationInstance))
      return;
    navigationInstance.ExitStrategy?.Cleanup();
    if ((Object) navigationInstance.PathIndicator != (Object) null)
      navigationInstance.PathIndicator.ExitDrawLine();
    if ((Object) navigationInstance.EntityData?.BeObject != (Object) null)
      EntityExtension.HideEntityWithLoading(navigationInstance.EntityData.Id);
    this._instances.Remove(trackType);
    if (this._instances.Count != 0)
      return;
    this.StopExitCheck();
  }

  public void StopAll()
  {
    this._typesToRemoveCache.Clear();
    this._typesToRemoveCache.AddRange((IEnumerable<TrackType>) this._instances.Keys);
    foreach (TrackType trackType in this._typesToRemoveCache)
      this.StopNavigation(trackType);
  }

  private void StartExitCheck()
  {
    this.StopExitCheck();
    this._isCheckingExit = true;
    this._exitCheckCoroutine = Timing.RunCoroutine(this.CheckExitConditions());
  }

  private void StopExitCheck()
  {
    if (this._exitCheckCoroutine.IsValid)
      Timing.KillCoroutines(this._exitCheckCoroutine);
    this._isCheckingExit = false;
  }

  private IEnumerator<float> CheckExitConditions()
  {
    while (this._instances.Count > 0)
    {
      yield return Timing.WaitForSeconds(0.5f);
      this._typesToRemoveCache.Clear();
      foreach (KeyValuePair<TrackType, NavigationLineRenderer.NavigationInstance> instance in this._instances)
      {
        NavigationLineRenderer.NavigationInstance navigationInstance = instance.Value;
        INavigationExitStrategy exitStrategy = navigationInstance.ExitStrategy;
        if ((exitStrategy != null ? (exitStrategy.ShouldExit(navigationInstance.TargetUnit, navigationInstance.TargetPos) ? 1 : 0) : 0) != 0)
          this._typesToRemoveCache.Add(instance.Key);
      }
      foreach (TrackType trackType in this._typesToRemoveCache)
        Singleton<TrackSystem>.instance.StopTracking(trackType);
    }
    this._isCheckingExit = false;
  }

  private class NavigationInstance
  {
    public TrackType TrackType;
    public BeUnit TargetUnit;
    public Vector3 TargetPos;
    public CommonEntityData EntityData;
    public TrackNavigationLine PathIndicator;
    public INavigationExitStrategy ExitStrategy;
    public NavigationVisualParams VisualParams;
  }
}
