// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ILevelMechaInter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime.Level;

#nullable disable
namespace TPS.RunTime;

public interface ILevelMechaInter
{
  LevelMechaData levelMechaData { get; }

  void SetMechaSquad(Dictionary<int, ItemData> characterIDs);
}
