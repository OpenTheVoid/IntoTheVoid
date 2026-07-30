// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Multiplayer.RORMultiplayerEnemyGroupSpawner
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.Spawner;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Multiplayer;

public class RORMultiplayerEnemyGroupSpawner : ICounter, IThreatFilterSpawner
{
  private Vector3 threatBoxCenter;
  private Vector3 threatBoxSize;
  private Quaternion threatBoxRot;

  public void SetThreatInfo(MultiplayerEnemyThreatBox boxConf)
  {
    this.threatBoxCenter = new Vector3(boxConf.Center.x, boxConf.Center.y, boxConf.Center.z);
    this.threatBoxSize = new Vector3(boxConf.Size.x, boxConf.Size.y, boxConf.Size.z);
    this.threatBoxRot = Quaternion.Euler(new Vector3(boxConf.Rot.x, boxConf.Rot.y, boxConf.Rot.z));
  }

  public void DelSpawnerUnit(BaseUnit beUnit)
  {
  }

  public bool IsPositionInBox(Vector3 pos)
  {
    Vector3 vector3_1 = Quaternion.Inverse(this.threatBoxRot) * (pos - this.threatBoxCenter);
    Vector3 vector3_2 = this.threatBoxSize * 0.5f;
    return (double) vector3_1.x >= -(double) vector3_2.x && (double) vector3_1.x <= (double) vector3_2.x && (double) vector3_1.y >= -(double) vector3_2.y && (double) vector3_1.y <= (double) vector3_2.y && (double) vector3_1.z >= -(double) vector3_2.z && (double) vector3_1.z <= (double) vector3_2.z;
  }
}
