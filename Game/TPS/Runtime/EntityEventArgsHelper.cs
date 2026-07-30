// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityEventArgsHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public class EntityEventArgsHelper : EventArgsHelper
{
  private readonly Dictionary<int, IEventTriggerCache> m_EventArgs;

  public static EntityEventArgsHelper Acquire() => DataHelper.GetEntityEventArgsHelper();

  public void Release() => DataHelper.ReleaseEntityEventArgsHelper(this);

  public int Count
  {
    get
    {
      Dictionary<int, IEventTriggerCache> eventArgs = this.m_EventArgs;
      return eventArgs == null ? 0 : (eventArgs.Count);
    }
  }

  public EntityEventArgsHelper() => this.m_EventArgs = new Dictionary<int, IEventTriggerCache>();

  public override void Clear()
  {
    foreach (KeyValuePair<int, IEventTriggerCache> eventArg in this.m_EventArgs)
      eventArg.Value?.Remove();
    this.m_EventArgs?.Clear();
  }

  public void Add(int type, IEventTriggerCache args) => this.m_EventArgs[type] = args;

  public void Remove(int type)
  {
    this.m_EventArgs[type]?.Remove();
    this.m_EventArgs?.Remove(type);
  }

  public bool TryGetValue(int type, out IEventTriggerCache args)
  {
    return this.m_EventArgs.TryGetValue(type, out args);
  }

  public bool ContainsKey(int type) => this.m_EventArgs.ContainsKey(type);
}
