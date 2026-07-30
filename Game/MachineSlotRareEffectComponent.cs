// Decompiled with JetBrains decompiler
// Type: MachineSlotRareEffectComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class MachineSlotRareEffectComponent : EntityComponentBase
{
  public SharedPInt m_Rare;

  public override void OnAwake(int uid) => this.m_Rare?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    MachineSlotRareEffectComponent rareEffectComponent = ReferencePool.Acquire<MachineSlotRareEffectComponent>();
    rareEffectComponent.m_Rare = this.m_Rare?.Copy();
    return (IComponent) rareEffectComponent;
  }

  public override void Clear()
  {
    SharedPInt rare = this.m_Rare;
    if (rare == null)
      return;
    ((IReference) rare).Release();
  }

  public override bool OnEnter()
  {
    ItemSht slotMaxRare = Singleton<ItemDropManager>.instance.GetSlotMaxRare((this.m_Entity?.OriginalCreator ?? (BeUnit) this.m_Entity).UID);
    if (slotMaxRare == null)
    {
      LogManager.LogError("没有找到赌博机最大物品rare");
      return false;
    }
    if (this.m_Rare != null)
    {
      this.m_Rare.SetValue(slotMaxRare.Rare);
      return false;
    }
    LogManager.LogError($"Item获取对应的Rare失败,itemID={slotMaxRare.ID},itemType={slotMaxRare.ItemType},itemCap={slotMaxRare.ItemCategory}");
    return false;
  }

  public override bool OnExit() => true;
}
