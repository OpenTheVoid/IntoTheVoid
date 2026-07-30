// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.TagInterface
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime.Quest;

public interface TagInterface
{
  Dictionary<string, int> stepTag { get; set; }

  bool CheckTagValue(GameTagManager.TagCheck cond, string questTag, string result);

  int GetTag(string questTag);

  void SetTag(string questTag, int tagValue);

  void AddTag(string questTag, int tagValue);
}
