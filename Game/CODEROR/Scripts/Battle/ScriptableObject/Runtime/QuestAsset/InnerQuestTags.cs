// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.InnerQuestTags
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset;

[Serializable]
public struct InnerQuestTags
{
  public List<QuestTagAsset> tags;

  public void TryAddRange(List<QuestTagAsset> l)
  {
    foreach (QuestTagAsset questTagAsset in l)
    {
      if (!this.tags.Contains(questTagAsset))
        this.tags.Add(questTagAsset);
    }
  }
}
