// Decompiled with JetBrains decompiler
// Type: UnitStateFlag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
[Flags]
public enum UnitStateFlag
{
  None = 0,
  NeedDestroy = 1,
  IgnoreTimeScale = 2,
  SystemIgnoreTimeScale = 4,
}
