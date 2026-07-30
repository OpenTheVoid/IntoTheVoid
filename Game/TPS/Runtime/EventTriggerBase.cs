// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EventTriggerBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public abstract class EventTriggerBase : IPoolable
{
  public bool IsInPool { get; set; }

  public Dictionary<int, FastList<CondAndComp>> TriggerDic { get; set; }

  public Dictionary<int, FastList<CondAndComp>> SubTriggerDic { get; set; }

  protected FastList<CondAndComp> GetOrCreateTriggerList(int triggerType, bool isSubTrigger = false)
  {
    Dictionary<int, FastList<CondAndComp>> dictionary = isSubTrigger ? this.SubTriggerDic : this.TriggerDic;
    if (dictionary == null)
    {
      dictionary = new Dictionary<int, FastList<CondAndComp>>();
      if (isSubTrigger)
        this.SubTriggerDic = dictionary;
      else
        this.TriggerDic = dictionary;
    }
    FastList<CondAndComp> triggerList;
    if (!dictionary.TryGetValue(triggerType, out triggerList))
    {
      triggerList = new FastList<CondAndComp>();
      dictionary[triggerType] = triggerList;
    }
    return triggerList;
  }

  public virtual void RefreshCache()
  {
    this.TriggerDic?.Clear();
    this.TriggerDic = (Dictionary<int, FastList<CondAndComp>>) null;
    this.SubTriggerDic?.Clear();
    this.SubTriggerDic = (Dictionary<int, FastList<CondAndComp>>) null;
  }

  protected static void GetFuncName(CondAndComp copy, List<string> executedFunctions)
  {
    if (copy.FuncList == null)
      return;
    foreach (IComponent func in copy.FuncList)
    {
      if (func != null)
        executedFunctions.Add(func.GetType().Name);
    }
  }

  private static string GetComponentFriendlyName(IComponent component) => string.Empty;

  protected List<string> GetExecutedFuncName(bool result, FastList<CondAndComp> events)
  {
    return (List<string>) null;
  }

  protected static List<string> GetExecutedFuncName(bool result, CondAndComp[] tempTriggerEvent)
  {
    return (List<string>) null;
  }

  public virtual void OnSpawn()
  {
  }

  public virtual void OnDespawn()
  {
    if (this.TriggerDic != null)
    {
      foreach (KeyValuePair<int, FastList<CondAndComp>> keyValuePair in this.TriggerDic)
      {
        if (keyValuePair.Value != null)
        {
          for (int index = 0; index < keyValuePair.Value.Count; ++index)
          {
            if (keyValuePair.Value.Items[index] != null)
            {
              CondAndComp.Release(keyValuePair.Value.Items[index]);
              keyValuePair.Value.Items[index] = (CondAndComp) null;
            }
          }
          keyValuePair.Value.Clear(true);
        }
      }
      this.TriggerDic.Clear();
    }
    if (this.SubTriggerDic == null)
      return;
    foreach (KeyValuePair<int, FastList<CondAndComp>> keyValuePair in this.SubTriggerDic)
    {
      if (keyValuePair.Value != null)
      {
        for (int index = 0; index < keyValuePair.Value.Count; ++index)
        {
          if (keyValuePair.Value.Items[index] != null)
          {
            CondAndComp.Release(keyValuePair.Value.Items[index]);
            keyValuePair.Value.Items[index] = (CondAndComp) null;
          }
        }
        keyValuePair.Value.Clear(true);
      }
    }
    this.SubTriggerDic.Clear();
  }

  public virtual void OnDestroy()
  {
    this.TriggerDic = (Dictionary<int, FastList<CondAndComp>>) null;
    this.SubTriggerDic = (Dictionary<int, FastList<CondAndComp>>) null;
  }
}
