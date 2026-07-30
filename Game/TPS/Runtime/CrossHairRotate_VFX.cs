// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CrossHairRotate_VFX
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CrossHairRotate_VFX : EffectComponent
{
  public float angle;
  public float time;
  public bool isReturn;
  public float returnTime;

  public override void Enter(GameObject ownerObj)
  {
  }

  public override void Exit(GameObject ownerObj)
  {
  }

  public override void TakeEffect(GameObject ownerObj, float speed = 1f)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<CrossHairRotate_VFX>("UISetCrossHairsRotate", this);
  }
}
