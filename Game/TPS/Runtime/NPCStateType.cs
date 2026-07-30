// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.NPCStateType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public enum NPCStateType
{
  [Header("静止中")] InIdle,
  [Header("移动中")] InMoving,
  [Header("跟随中")] InFollow,
  [Header("禁止移动")] DontMove,
}
