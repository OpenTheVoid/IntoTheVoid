// Decompiled with JetBrains decompiler
// Type: NormalRegisterRelicIDComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class NormalRegisterRelicIDComponent : EntityComponentBase
{
  public SharedPInt m_ItemID;

  public override void OnAwake(int uid) => this.m_ItemID?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    NormalRegisterRelicIDComponent relicIdComponent = ReferencePool.Acquire<NormalRegisterRelicIDComponent>();
    relicIdComponent.m_ItemID = this.m_ItemID?.Copy();
    return (IComponent) relicIdComponent;
  }

  public override void Clear()
  {
    SharedPInt itemId = this.m_ItemID;
    if (itemId == null)
      return;
    ((IReference) itemId).Release();
  }

  public override bool OnEnter() => this.RegisterRelicID();

  private bool RegisterRelicID()
  {
    if (this.m_Entity == null || !(bool) (Object) this.m_EntityObj)
    {
      LogManager.ECLogError((EntityComponentBase) this, "实体注册relic 数据出错");
      return false;
    }
    SharedPInt itemId = this.m_ItemID;
    if (itemId == null || itemId.Value <= 0)
    {
      LogManager.ECLogError((EntityComponentBase) this, $"m_ItemID Config Error:{this.m_ItemID?.Value}");
      return false;
    }
    if (Singleton<ExcelDataLoader>.instance.Get<ItemSht>(this.m_ItemID.Value) == null)
    {
      LogManager.ECLogError((EntityComponentBase) this, "itemSht cant find");
      return false;
    }
    Singleton<LevelManager>.instance.AddEntityRelic(this.m_Entity.UID, this.m_ItemID.Value);
    return true;
  }
}
