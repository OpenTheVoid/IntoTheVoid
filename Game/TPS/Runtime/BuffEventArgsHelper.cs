// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BuffEventArgsHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public class BuffEventArgsHelper : EventArgsHelper
{
  private readonly Dictionary<BuffTriggerEventType, IEventTriggerCache> m_EventArgs;

  public static BuffEventArgsHelper Acquire() => DataHelper.GetBuffEventArgsHelper();

  public void Release() => DataHelper.ReleaseBuffEventArgsHelper(this);

  public BuffEventArgsHelper()
  {
    this.m_EventArgs = new Dictionary<BuffTriggerEventType, IEventTriggerCache>();
  }

  public override void Clear() => this.m_EventArgs?.Clear();

  public void Add(BuffTriggerEventType type, IEventTriggerCache args)
  {
    this.m_EventArgs[type] = args;
  }

  public void Remove(BuffTriggerEventType type) => this.m_EventArgs?.Remove(type);

  public bool TryGetValue(BuffTriggerEventType type, out IEventTriggerCache args)
  {
    return this.m_EventArgs.TryGetValue(type, out args);
  }
}
