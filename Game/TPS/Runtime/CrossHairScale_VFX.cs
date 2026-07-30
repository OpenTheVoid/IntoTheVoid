// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CrossHairScale_VFX
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CrossHairScale_VFX : EffectComponent
{
  public CrossHairScale_VFX.AimType aimType;
  public float scale = 2f;
  public float distance = 8f;
  public float timer = 0.1f;
  public float firstScale = 1f;
  public float firstDis;
  public float firstTime;
  public float secondTime = 0.3f;

  public override void Enter(GameObject ownerObj)
  {
  }

  public override void Exit(GameObject ownerObj)
  {
  }

  public override void TakeEffect(GameObject ownerObj, float speed = 1f)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<CrossHairScale_VFX>("UISetCrossHairsScale", this);
  }

  public enum AimType
  {
    Circle,
    Cross,
  }
}
