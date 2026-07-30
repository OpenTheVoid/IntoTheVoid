// Decompiled with JetBrains decompiler
// Type: EnemyRegularSector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
public class EnemyRegularSector : EnemyComposer
{
  protected override void InternalCompose(int count)
  {
    base.InternalCompose(count);
    if (!GameEventManager.HasGameEvents((BaseUnit) this.m_CasterObj.beUnit, "GameEventMachineGun"))
      GameEventManager.AddGameEvent((BaseUnit) this.m_CasterObj.beUnit, (IGameEvent) new GameEventMachineGun());
    if (!(Singleton<GameEventManager>.instance.GetSpecifyGameEvents((BaseUnit) this.m_CasterObj.beUnit, "GameEventMachineGun") is GameEventMachineGun specifyGameEvents))
      return;
    specifyGameEvents.Invoke(this.m_MaxCount, this.m_Loop);
    Vector3 vector3 = this.m_CasterObj.gameObject.transform.InverseTransformPoint(this.GetCenterStartPos(this.m_Data));
    Quaternion centerRotation = this.GetCenterRotation(this.m_CasterObj);
    Vector3 position = vector3 + this.m_Data.startPosDynamic;
    int num1 = 100;
    for (int index = 0; index < this.m_Count; ++index)
    {
      Vector3 startRotSpaceDynamic = this.m_Data.startRotSpaceDynamic;
      float x = startRotSpaceDynamic.x;
      float y = startRotSpaceDynamic.y;
      double z = (double) startRotSpaceDynamic.z;
      Quaternion quaternion1 = centerRotation;
      Quaternion quaternion2 = Quaternion.AngleAxis(x * (float) (specifyGameEvents.Center - specifyGameEvents.CurIndex), Vector3.left) * quaternion1;
      Quaternion quaternion3 = Quaternion.AngleAxis(y * (float) (specifyGameEvents.Center - specifyGameEvents.CurIndex), Vector3.up) * quaternion2;
      double num2 = (double) (specifyGameEvents.Center - specifyGameEvents.CurIndex);
      Quaternion quaternion4 = Quaternion.AngleAxis((float) (z * num2), Vector3.forward) * quaternion3;
      this.m_PosArray[index] = this.m_CasterObj.gameObject.transform.TransformPoint(position);
      this.m_RotationArray[index] = quaternion4;
      Vector3 end = this.m_PosArray[index] + quaternion4 * Vector3.forward * (float) num1;
      Debug.DrawLine(this.m_PosArray[index], end, Color.yellow, 5f, false);
    }
  }
}
