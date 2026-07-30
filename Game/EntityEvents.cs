// Decompiled with JetBrains decompiler
// Type: EntityEvents
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;
using Sirenix.Serialization;
using TPS.RunTime;

#nullable disable
public class EntityEvents : IReference
{
  public EntityTriggerType eType;
  [OdinSerialize]
  public GroupBase[] groupArray;
  public EntitySubTriggerEventType eventType;

  public EntityEvents Copy()
  {
    EntityEvents entityEvents = ReferencePool.Acquire<EntityEvents>();
    entityEvents.eType = this.eType;
    entityEvents.eventType = this.eventType;
    if (this.groupArray != null)
    {
      entityEvents.groupArray = GameFramework.Pool.ArrayPool<GroupBase>.Shared.Rent(this.groupArray.Length);
      for (int index = 0; index < this.groupArray.Length; ++index)
        entityEvents.groupArray[index] = this.groupArray[index]?.Copy();
    }
    return entityEvents;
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
