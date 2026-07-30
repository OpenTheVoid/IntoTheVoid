// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.ActionConditionParams
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime.Quest;

public class ActionConditionParams
{
  public readonly int key;
  public Action callback;
  public readonly QuestActionDelegate type;
  public InvokeActionParams param;

  public ActionConditionParams(int key, QuestActionDelegate type)
  {
    this.key = key;
    this.type = type;
  }
}
