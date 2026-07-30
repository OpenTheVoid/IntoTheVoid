// Decompiled with JetBrains decompiler
// Type: Frame.Render.FightEndState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Procedure;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;
using UnityEngine.Rendering;

using ProcedureBase = GameFramework.Procedure.ProcedureBase;

#nullable disable
namespace Frame.Render;

public class FightEndState(RenderStateType renderType) : StateBase(renderType)
{
  public override void OnEnter()
  {
    Volume volume = Singleton<CutSceneManager>.instance.Volume;
    if (!(bool) (Object) volume)
      return;
    Volume component1 = volume.GetComponent<Volume>();
    if (!(bool) (Object) component1 || !(bool) (Object) component1.profile)
      return;
    HalfTone component2;
    if (component1.profile.TryGet<HalfTone>(out component2))
      component2.active = false;
    RadialBlur component3;
    if (!component1.profile.TryGet<RadialBlur>(out component3))
      return;
    component3.active = false;
  }

  public override bool CanEnter()
  {
    ProcedureBase currentProcedure = GameEntry.Procedure.CurrentProcedure;
    return currentProcedure is ProcedureBattle || currentProcedure is ProcedureBattleTest;
  }
}
