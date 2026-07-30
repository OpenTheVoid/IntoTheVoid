// Decompiled with JetBrains decompiler
// Type: BuffEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;
using Sirenix.Serialization;
using TPS.RunTime;

#nullable disable
public class BuffEvent : IReference
{
  public BuffTriggerType eType;
  public BuffTriggerEventType eventType;
  [OdinSerialize]
  public GroupBase[] groupArray;

  public BuffEvent Copy()
  {
    BuffEvent buffEvent = ReferencePool.Acquire<BuffEvent>();
    buffEvent.eType = this.eType;
    buffEvent.eventType = this.eventType;
    if (this.groupArray != null)
    {
      buffEvent.groupArray = GameFramework.Pool.ArrayPool<GroupBase>.Shared.Rent(this.groupArray.Length);
      for (int index = 0; index < this.groupArray.Length; ++index)
        buffEvent.groupArray[index] = this.groupArray[index]?.Copy();
    }
    return buffEvent;
  }

  public void ResetReferenceID()
  {
    if (this.groupArray == null)
      return;
    for (int index = 0; index < this.groupArray.Length; ++index)
      this.groupArray[index]?.ResetReferenceID();
  }

  public void Clear()
  {
    if (this.groupArray == null)
      return;
    for (int index = 0; index < this.groupArray.Length; ++index)
    {
      GroupBase group = this.groupArray[index];
      if (group != null)
        ((IReference) group).Release();
    }
    GameFramework.Pool.ArrayPool<GroupBase>.Shared.Return(this.groupArray, true);
  }
}
