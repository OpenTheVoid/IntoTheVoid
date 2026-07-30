// Decompiled with JetBrains decompiler
// Type: MyInk.MapDialogue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.UI.SystemUI;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPSData;
using TPSFramework;



#nullable disable
namespace MyInk;

public class MapDialogue : DefaultDialogue
{
  protected override void RegisterEvent() => base.RegisterEvent();

  protected override void UnRegisterEvent()
  {
    base.UnRegisterEvent();
    Opsive.Shared.Events.EventHandler.UnregisterEvent("MapEntityLoaded", new Action(this.OnMapLoadFinished));
  }

  public override void EnterDialogue(
    FungusSht fungusSht,
    Action callback = null,
    params object[] userData)
  {
    base.EnterDialogue(fungusSht, callback, Array.Empty<object>());
  }

  protected override void SetDialogueUI()
  {
    BaseObject currentMapEntity = UILevelManager.GetCurrentMapEntity();
    CommonEntityObject droneEntityObj = UILevelManager.DroneEntityObj;
    if (!(bool) (UnityEngine.Object) currentMapEntity || !(bool) (UnityEngine.Object) droneEntityObj)
      Opsive.Shared.Events.EventHandler.RegisterEvent("MapEntityLoaded", new Action(this.OnMapLoadFinished));
    else
      base.SetDialogueUI();
  }

  private void OnMapLoadFinished() => base.SetDialogueUI();
}
