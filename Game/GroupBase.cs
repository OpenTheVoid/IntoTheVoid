// Decompiled with JetBrains decompiler
// Type: GroupBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;
using TPS.RunTime;

#nullable disable
public class GroupBase : IReference
{
  public ConditionBase[] conditionArray;
  public IComponent[] componentArray;

  public GroupBase Copy()
  {
    GroupBase groupBase = ReferencePool.Acquire<GroupBase>();
    groupBase.conditionArray = GameFramework.Pool.ArrayPool<ConditionBase>.Shared.Rent(this.conditionArray.Length);
    for (int index = 0; index < this.conditionArray.Length; ++index)
      groupBase.conditionArray[index] = (ConditionBase) this.conditionArray[index]?.Copy();
    groupBase.componentArray = GameFramework.Pool.ArrayPool<IComponent>.Shared.Rent(this.componentArray.Length);
    for (int index = 0; index < this.componentArray.Length; ++index)
      groupBase.componentArray[index] = this.componentArray[index]?.Copy();
    return groupBase;
  }

  public void ResetReferenceID()
  {
    if (this.conditionArray != null)
    {
      for (int index = 0; index < this.conditionArray.Length; ++index)
        this.conditionArray[index]?.OnAwake(0);
    }
    if (this.componentArray == null)
      return;
    for (int index = 0; index < this.componentArray.Length; ++index)
      this.componentArray[index]?.OnAwake(0);
  }

  public void Clear()
  {
    if (this.conditionArray != null && this.conditionArray.Length != 0)
    {
      for (int index = 0; index < this.conditionArray.Length; ++index)
      {
        ConditionBase condition = this.conditionArray[index];
        if (condition != null)
          ((IReference) condition).Release();
      }
      GameFramework.Pool.ArrayPool<ConditionBase>.Shared.Return(this.conditionArray, true);
    }
    if (this.componentArray == null)
      return;
    for (int index = 0; index < this.componentArray.Length; ++index)
    {
      IComponent component = this.componentArray[index];
      if (component != null)
        ((IReference) component).Release();
    }
    GameFramework.Pool.ArrayPool<IComponent>.Shared.Return(this.componentArray, true);
  }
}
