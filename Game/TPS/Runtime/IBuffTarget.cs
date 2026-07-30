// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.IBuffTarget
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime;

public interface IBuffTarget
{
  IBuffTargetView BuffTargetView { get; }

  BeUnit GetBeUnit();

  BeObject GetBeObject();

  string GetName();

  bool IsDead { get; }

  bool isDestroyed { get; }

  InfinityFlags<BuffFlag> ImmuneFlag { get; set; }

  Dictionary<BuffTag, int> ImmuneTagDic { get; set; }

  void BuffModifyState();
}
