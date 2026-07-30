// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.TagHandle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPSData;

#nullable disable
namespace TPS.RunTime.Quest;

public static class TagHandle
{
  private static readonly Dictionary<string, TagData> tagValues = new Dictionary<string, TagData>();
  private static readonly List<string> tempKeys = new List<string>();

  public static void ChangeTag(string questTag, int tagValue, ActionTag type)
  {
    TagData existData;
    if (!TagHandle.tagValues.TryGetValue(questTag, out existData))
    {
      TagHandle.tagValues.Add(questTag, new TagData(questTag, type, tagValue));
    }
    else
    {
      TagHandle.HandleExistingTag(ref existData, type, tagValue);
      TagHandle.tagValues[questTag] = existData;
    }
  }

  private static void HandleExistingTag(ref TagData existData, ActionTag newType, int newValue)
  {
    if (newType == ActionTag.AddSynchronizeTag || newType == ActionTag.UpdateSynchronizeTag)
    {
      existData.type = newType;
      existData.value = newType == ActionTag.AddSynchronizeTag ? existData.value + newValue : newValue;
    }
    else
    {
      switch (existData.type)
      {
        case ActionTag.Add:
          TagHandle.HandleAddType(ref existData, newType, newValue);
          break;
        case ActionTag.Update:
          TagHandle.HandleUpdateType(ref existData, newType, newValue);
          break;
        default:
          existData.value = newValue;
          break;
      }
    }
  }

  private static void HandleAddType(ref TagData existData, ActionTag newType, int newValue)
  {
    if (newType != ActionTag.Add)
    {
      if (newType == ActionTag.Update)
      {
        existData.type = ActionTag.Update;
        existData.value = newValue;
      }
      else
        existData.value = Math.Max(existData.value, newValue);
    }
    else
      existData.value += newValue;
  }

  private static void HandleUpdateType(ref TagData existData, ActionTag newType, int newValue)
  {
    if (newType != ActionTag.Add)
    {
      if (newType == ActionTag.Update)
        existData.value = newValue;
      else
        existData.value = Math.Max(existData.value, newValue);
    }
    else
      existData.value += newValue;
  }

  public static void LateUpdate()
  {
    if (TagHandle.tagValues.Count <= 0)
      return;
    LuaCSharpBridgeUtil.ChangeTagValue(TagHandle.tagValues);
    GlobalEvent.DispatchEvent("OnStepTagChange");
    TagHandle.tempKeys.AddRange((IEnumerable<string>) TagHandle.tagValues.Keys);
    TagHandle.tagValues.Clear();
    foreach (string tempKey in TagHandle.tempKeys)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<string>("QuestSyncTag", tempKey);
    TagHandle.tempKeys.Clear();
    Opsive.Shared.Events.EventHandler.ExecuteEvent("OnStepTagChange");
    Singleton<QuestManager>.GetInstance().SetDirty();
  }
}
