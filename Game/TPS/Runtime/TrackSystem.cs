// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TrackSystem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class TrackSystem : Singleton<TrackSystem>
{
  private NavigationLineRenderer _navigationRenderer;
  private readonly Dictionary<TrackType, TrackSystem.ActiveTracking> _activeTrackings = new Dictionary<TrackType, TrackSystem.ActiveTracking>();

  public override void Init()
  {
    base.Init();
    this._navigationRenderer = new NavigationLineRenderer();
    this._navigationRenderer.Init();
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool, InteractiveUnit>("WithWall", new Action<bool, InteractiveUnit>(this.OnWithWallChanged));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool, InteractiveUnit>("InteractiveTriggerChange", new Action<bool, InteractiveUnit>(this.OnTriggerChanged));
    Opsive.Shared.Events.EventHandler.RegisterEvent("RecycleMainInteractive", new Action(this.OnRecycleInteractive));
  }

  public override void UnInit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool, InteractiveUnit>("WithWall", new Action<bool, InteractiveUnit>(this.OnWithWallChanged));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool, InteractiveUnit>("InteractiveTriggerChange", new Action<bool, InteractiveUnit>(this.OnTriggerChanged));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("RecycleMainInteractive", new Action(this.OnRecycleInteractive));
    this._navigationRenderer?.UnInit();
    this.ClearAllPresentations();
    base.UnInit();
  }

  public void StartTracking(TrackTargetInfo info)
  {
    if (info == null || info.Target == null || (UnityEngine.Object) info.Target.beObject == (UnityEngine.Object) null)
      return;
    TrackType trackType = info.TrackType;
    this.StopTracking(trackType);
    TrackSystem.ActiveTracking activeTracking = new TrackSystem.ActiveTracking()
    {
      Target = info.Target,
      TrackType = trackType
    };
    this._navigationRenderer.StartNavigation(trackType, info.Target, info.ExitStrategy, info.NavigationParams);
    if (info.ShowArrow && info.ArrowConfig != null)
      activeTracking.ArrowGuid = this.CreateArrow(info);
    this._activeTrackings[trackType] = activeTracking;
  }

  public void StopTracking(TrackType trackType)
  {
    this._navigationRenderer.StopNavigation(trackType);
    TrackSystem.ActiveTracking activeTracking;
    if (!this._activeTrackings.TryGetValue(trackType, out activeTracking))
      return;
    if (activeTracking.ArrowGuid != null)
      Singleton<UIGuidManager>.GetInstance().RemoveGuid(activeTracking.ArrowGuid);
    this._activeTrackings.Remove(trackType);
  }

  public bool HasActiveTracking(TrackType trackType)
  {
    return this._activeTrackings.ContainsKey(trackType);
  }

  public void ClearAllPresentations()
  {
    foreach (TrackType trackType in new List<TrackType>((IEnumerable<TrackType>) this._activeTrackings.Keys))
      this.StopTracking(trackType);
  }

  private void OnWithWallChanged(bool isOverlap, InteractiveUnit unit)
  {
    foreach (KeyValuePair<TrackType, TrackSystem.ActiveTracking> activeTracking in this._activeTrackings)
    {
      if (activeTracking.Value.Target == unit && activeTracking.Value.ArrowGuid != null)
        activeTracking.Value.ArrowGuid.SetAlpha(isOverlap ? 0.7f : 1f);
    }
  }

  private void OnTriggerChanged(bool isTrigger, InteractiveUnit unit)
  {
    foreach (KeyValuePair<TrackType, TrackSystem.ActiveTracking> activeTracking in this._activeTrackings)
    {
      if (activeTracking.Value.Target == unit && activeTracking.Value.ArrowGuid != null)
        activeTracking.Value.ArrowGuid.SetActive(!isTrigger);
    }
  }

  private void OnRecycleInteractive() => this.ClearAllPresentations();

  private UIArrowGuid CreateArrow(TrackTargetInfo info)
  {
    if ((UnityEngine.Object) info.Target?.beObject == (UnityEngine.Object) null || info.ArrowConfig == null)
      return (UIArrowGuid) null;
    string path = (string) null;
    if (!ResourceSheetMananger.GetPath(info.ArrowConfig.ResourceID, ref path))
      return (UIArrowGuid) null;
    UIArrowGuid guid = Singleton<UIGuidManager>.GetInstance().AddGuid(info.Target.beObject.transform, path, info.ArrowConfig.Offset, (List<IUIArrowGuidExt>) null);
    if (info.ArrowConfig.ShowDistance)
    {
      BeUnit target = info.Target;
      guid.UpdateFunc += (Action) (() =>
      {
        if ((UnityEngine.Object) guid.Arrows == (UnityEngine.Object) null)
          return;
        int distance = this.GetDistance(target.beObject);
        if (distance < 0)
          return;
        guid.UpdateDistance($"{distance}米");
      });
    }
    return guid;
  }

  private int GetDistance(BeObject obj)
  {
    if ((UnityEngine.Object) obj == (UnityEngine.Object) null || Singleton<CharacterManager>.instance.Character == null || Singleton<CharacterManager>.instance.Character.Invalid())
      return -1;
    Vector3 position = Singleton<CharacterManager>.instance.Character.beObject.gameObject.transform.position;
    return (int) Mathf.Abs(Vector3.Distance(obj.transform.position, position));
  }

  private class ActiveTracking
  {
    public TrackType TrackType;
    public BeUnit Target;
    public UIArrowGuid ArrowGuid;
  }
}
