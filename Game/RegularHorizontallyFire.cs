// Decompiled with JetBrains decompiler
// Type: RegularHorizontallyFire
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
public class RegularHorizontallyFire : EntityComposer
{
  protected override void InternalCompose(int count)
  {
    base.InternalCompose(count);
    if ((Object) this.m_CasterObj == (Object) null || this.m_CasterObj.beUnit == null)
      return;
    if (!GameEventManager.HasGameEvents((BaseUnit) this.m_CasterObj.beUnit, "GameEventMachineGun"))
      GameEventManager.AddGameEvent((BaseUnit) this.m_CasterObj.beUnit, (IGameEvent) new GameEventMachineGun());
    if (!(Singleton<GameEventManager>.instance.GetSpecifyGameEvents((BaseUnit) this.m_CasterObj.beUnit, "GameEventMachineGun") is GameEventMachineGun specifyGameEvents))
      return;
    specifyGameEvents.Invoke(this.m_MaxCount, this.m_Loop);
    Vector3 inverseTransPos = this.GetInverseTransPos(this.com, this.GetCenterStartPos(this.com));
    Quaternion centerRotation = this.GetCenterRotation(this.com, this.m_CasterObj);
    for (int index = 0; index < this.m_Count; ++index)
    {
      Vector3 worldOffsetPos = this.GetWorldOffsetPos(this.com, inverseTransPos + this.com.startPosSpaceDynamic.Value * (float) (specifyGameEvents.CurIndex - specifyGameEvents.Center));
      this.m_PosArray[index] = worldOffsetPos;
      this.m_RotationArray[index] = centerRotation;
    }
  }

  public override EntityComposition ComposeOne()
  {
    EntityComposition entityComposition = EntityComposition.New();
    if (!GameEventManager.HasGameEvents((BaseUnit) this.m_CasterObj.beUnit, "GameEventMachineGun"))
      GameEventManager.AddGameEvent((BaseUnit) this.m_CasterObj.beUnit, (IGameEvent) new GameEventMachineGun());
    if (!(Singleton<GameEventManager>.instance.GetSpecifyGameEvents((BaseUnit) this.m_CasterObj.beUnit, "GameEventMachineGun") is GameEventMachineGun specifyGameEvents))
      return entityComposition;
    specifyGameEvents.Invoke(this.m_MaxCount, this.m_Loop);
    Vector3 inverseTransPos = this.GetInverseTransPos(this.com, this.GetCenterStartPos(this.com));
    Quaternion centerRotation = this.GetCenterRotation(this.com, this.m_CasterObj);
    Vector3 vector3 = this.com.startPosSpaceDynamic.Value * (float) (specifyGameEvents.CurIndex - specifyGameEvents.Center);
    Vector3 startPos = inverseTransPos + vector3;
    entityComposition.Position = this.GetWorldOffsetPos(this.com, startPos);
    entityComposition.Rotation = centerRotation;
    return entityComposition;
  }
}
