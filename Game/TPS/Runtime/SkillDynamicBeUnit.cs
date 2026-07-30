// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillDynamicBeUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class SkillDynamicBeUnit
{
  [SerializeField]
  public string parmasName;
  [SerializeField]
  private int hashKey;

  public SkillDynamicBeUnit(int hashKey, string parmasName)
  {
    this.hashKey = hashKey;
    this.parmasName = parmasName;
  }

  public BeUnit GetValue(int excelID, int uid)
  {
    return DynamicParamsPool.GetParams<BeUnit>(excelID, this.hashKey, uid);
  }

  public int HashKey => this.hashKey;

  public bool InvalidHashKey() => this.hashKey > 0;

  public static SkillDynamicBeUnit Default() => new SkillDynamicBeUnit(-1, "static");

  public bool IsStatic() => this.hashKey == 0 || this.hashKey == -1;
}
