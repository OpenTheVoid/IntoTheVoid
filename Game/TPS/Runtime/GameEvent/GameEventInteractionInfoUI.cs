// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventInteractionInfoUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using System;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventInteractionInfoUI : IGameEvent, IComponentGameEvent
{
  private InteractiveUnit m_InteractiveUnit;
  public GameEventInteractionInfoUI.SpecialStatusInfo info;
  private bool m_IsDirty;
  private CoroutineHandle handle;

  public override bool AllowMultiple => false;

  public override string GameEventTag => nameof (GameEventInteractionInfoUI);

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this.m_InteractiveUnit = baseUnit as InteractiveUnit;
    if (this.m_InteractiveUnit == null || (UnityEngine.Object) this.m_InteractiveUnit.beObject == (UnityEngine.Object) null)
      return;
    this.info = new GameEventInteractionInfoUI.SpecialStatusInfo()
    {
      InteractiveUnit = this.m_InteractiveUnit
    };
    Opsive.Shared.Events.EventHandler.RegisterEvent<float, int>((object) this.m_InteractiveUnit, "MapGuidProgressUpdate", new Action<float, int>(this.SetProgressPer));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_InteractiveUnit, "OnDigginPause", new Action(this.SetPause));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_InteractiveUnit, "OnDiggingResume", new Action(this.SetResume));
    this.handle = Timing.CallContinuously((float) int.MaxValue, new Action(this.OnLateUpdate), MEC.Segment.LateUpdate);
  }

  public override void UnInit()
  {
    if (this.m_InteractiveUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<float, int>((object) this.m_InteractiveUnit, "MapGuidProgressUpdate", new Action<float, int>(this.SetProgressPer));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_InteractiveUnit, "OnDigginPause", new Action(this.SetPause));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_InteractiveUnit, "OnDiggingResume", new Action(this.SetResume));
    this.m_InteractiveUnit = (InteractiveUnit) null;
    this.info = (GameEventInteractionInfoUI.SpecialStatusInfo) null;
    Timing.KillCoroutines(this.handle);
  }

  private void OnLateUpdate()
  {
    if (!this.m_IsDirty)
      return;
    this.DispatchInfo();
    this.m_IsDirty = false;
  }

  private void DispatchInfo()
  {
    if (this.info == null)
      return;
    GlobalEvent.DispatchEvent(this.GameEventTag, (object) this.info);
  }

  private void SetProgressPer(float value1, int value2)
  {
    if (this.info == null)
      return;
    this.info.ProgressPer = value1 / (float) value2;
    this.m_IsDirty = true;
  }

  private void SetPause() => this.SetIsRun(false);

  private void SetResume() => this.SetIsRun(true);

  private void SetIsRun(bool active)
  {
    if (this.info == null)
      return;
    this.info.IsRun = active;
    this.m_IsDirty = true;
  }

  public class SpecialStatusInfo
  {
    public InteractiveUnit InteractiveUnit;
    public float ProgressPer;
    public bool IsRun;
  }
}
