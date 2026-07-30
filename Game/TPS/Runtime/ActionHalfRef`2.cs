// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ActionHalfRef`2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public delegate void ActionHalfRef<T1, in T2>(ref T1 t1, T2 t2);
