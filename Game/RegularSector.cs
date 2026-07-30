// Decompiled with JetBrains decompiler
// Type: RegularSector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
public class RegularSector : EntityComposer
{
  protected override void InternalCompose(int count)
  {
    base.InternalCompose(count);
    if (!GameEventManager.HasGameEvents((BaseUnit) this.m_CasterObj.beUnit, "GameEventMachineGun"))
      GameEventManager.AddGameEvent((BaseUnit) this.m_CasterObj.beUnit, (IGameEvent) new GameEventMachineGun());
    if (!(Singleton<GameEventManager>.instance.GetSpecifyGameEvents((BaseUnit) this.m_CasterObj.beUnit, "GameEventMachineGun") is GameEventMachineGun specifyGameEvents))
      return;
    specifyGameEvents.Invoke(this.m_MaxCount, this.m_Loop);
    Vector3 inverseTransPos = this.GetInverseTransPos(this.com, this.GetCenterStartPos(this.com));
    Quaternion centerRotation = this.GetCenterRotation(this.com, this.m_CasterObj);
    int num1 = 100;
    for (int index = 0; index < this.m_Count; ++index)
    {
      Vector3 vector3 = this.com.startRotSpaceDynamic.Value;
      float x = vector3.x;
      float y = vector3.y;
      double z = (double) vector3.z;
      Quaternion quaternion1 = centerRotation;
      Quaternion quaternion2 = Quaternion.AngleAxis(x * (float) (specifyGameEvents.Center - specifyGameEvents.CurIndex), Vector3.left) * quaternion1;
      Quaternion quaternion3 = Quaternion.AngleAxis(y * (float) (specifyGameEvents.Center - specifyGameEvents.CurIndex), Vector3.up) * quaternion2;
      double num2 = (double) (specifyGameEvents.Center - specifyGameEvents.CurIndex);
      Quaternion quaternion4 = Quaternion.AngleAxis((float) (z * num2), Vector3.forward) * quaternion3;
      Vector3 worldOffsetPos = this.GetWorldOffsetPos(this.com, inverseTransPos);
      this.m_PosArray[index] = worldOffsetPos;
      this.m_RotationArray[index] = quaternion4;
      Vector3 end = this.m_PosArray[index] + quaternion4 * Vector3.forward * (float) num1;
      Debug.DrawLine(this.m_PosArray[index], end, Color.yellow, 5f, false);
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
    Vector3 vector3 = this.com.startRotSpaceDynamic.Value;
    float x = vector3.x;
    float y = vector3.y;
    float z = vector3.z;
    Quaternion quaternion1 = centerRotation;
    Quaternion quaternion2 = Quaternion.AngleAxis(x * (float) (specifyGameEvents.Center - specifyGameEvents.CurIndex), Vector3.left) * quaternion1;
    Quaternion quaternion3 = Quaternion.AngleAxis(y * (float) (specifyGameEvents.Center - specifyGameEvents.CurIndex), Vector3.up) * quaternion2;
    Quaternion quaternion4 = Quaternion.AngleAxis(z * (float) (specifyGameEvents.Center - specifyGameEvents.CurIndex), Vector3.forward) * quaternion3;
    Vector3 worldOffsetPos = this.GetWorldOffsetPos(this.com, inverseTransPos);
    entityComposition.Position = worldOffsetPos;
    entityComposition.Rotation = quaternion4;
    return entityComposition;
  }
}
