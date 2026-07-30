// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.ILevelQuestMod
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime.Level;

public interface ILevelQuestMod
{
  void SelectLevelModItem(int itemID, int lv);

  List<(int, int)> allLevelMods { get; }

  List<(int, int)> ownerLevelMods { get; }
}
