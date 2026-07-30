// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EffectType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime;

[Flags]
public enum EffectType
{
  Indenpendent = 1,
  Undenpendent = 2,
  All = Undenpendent | Indenpendent, // 0x00000003
}
