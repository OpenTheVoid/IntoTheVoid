// Decompiled with JetBrains decompiler
// Type: MaterialValueTypeBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using Sirenix.Serialization;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public abstract class MaterialValueTypeBase : IMaterialValueType
{
  public float duration = 1000f;
  public Ease easeType = Ease.InSine;
  public bool changeMatWithNameConfig;
  [OdinSerialize]
  public List<string> childNameConfigs;

  public abstract void Play(BeObject beObject, string propertyName);
}
