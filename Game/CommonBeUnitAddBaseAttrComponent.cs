// Decompiled with JetBrains decompiler
// Type: CommonBeUnitAddBaseAttrComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using System;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CommonBeUnitAddBaseAttrComponent : CommonComponentBase
{
  public AttributeType addAttrType;
  public SharedPFloat m_Value;

  public override void EditorInit() => this.m_Value = SharedPFloat.Acquire();

  public override void OnAwake(int uid) => this.m_Value?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonBeUnitAddBaseAttrComponent baseAttrComponent = ReferencePool.Acquire<CommonBeUnitAddBaseAttrComponent>();
    baseAttrComponent.addAttrType = this.addAttrType;
    baseAttrComponent.m_Value = this.m_Value?.Copy();
    return (IComponent) baseAttrComponent;
  }

  public override void Clear()
  {
    SharedPFloat reference = this.m_Value;
    if (reference == null)
      return;
    ((IReference) reference).Release();
  }

  public override bool OnEnter()
  {
    BeUnit beUnit;
    switch (this.Type)
    {
      case ComponentType.Entity:
        beUnit = this.Caster;
        break;
      case ComponentType.SKill:
        beUnit = this.Caster;
        break;
      case ComponentType.Buff:
        beUnit = this.Target;
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
    if (beUnit == null)
      return false;
    SharedPFloat sharedPfloat = this.m_Value;
    float num = sharedPfloat != null ? sharedPfloat.Value : 0.0f;
    if ((double) num < 0.0)
    {
      switch (this.addAttrType)
      {
        case AttributeType.CurEnergy:
          if (GlobalConfig.instance.InfiniteEnergy | Singleton<BuffManager>.instance.UnitExistBuffFlag((IBuffTarget) beUnit, BuffFlag.InfiniteEnergy))
            return true;
          break;
        case AttributeType.CurAmmo:
          if (GlobalConfig.instance.InfiniteBullet | Singleton<BuffManager>.instance.UnitExistBuffFlag((IBuffTarget) beUnit, BuffFlag.InfiniteBullet))
            return true;
          break;
      }
    }
    if (this.addAttrType == AttributeType.CurHp && Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      if (beUnit.IsLocalPlayer())
      {
        int networkedId = Singleton<RoomManagerDemo>.instance.GetNetworkedId(beUnit);
        if (networkedId > 0)
          RoomManagerDemo.DelaySendDamage(networkedId, (int) -(double) num);
      }
      else if (beUnit is InteractiveUnit)
      {
        int networkedId = Singleton<RoomManagerDemo>.instance.GetNetworkedId(beUnit);
        if (networkedId != 0)
          RoomManagerDemo.DelaySendDamage(networkedId, (int) -(double) num);
      }
    }
    beUnit.AddAttrValue(this.addAttrType, num);
    return true;
  }

  public override bool OnExit() => true;
}
