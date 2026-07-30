// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntitySource
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public struct EntitySource : IDamageSourceInfoBase
{
  public EntityUnit entityUnit;

  public EntitySource(EntityUnit entityUnit)
  {
    this.entityUnit = entityUnit;
    this.ExcelID = entityUnit.ExcelID;
    this.damageSourcePoint = new Vector3();
  }

  public int ExcelID { get; set; }

  public Vector3 damageSourcePoint { get; set; }
}
