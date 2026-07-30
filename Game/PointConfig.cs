// Decompiled with JetBrains decompiler
// Type: PointConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
public struct PointConfig
{
  public PointConfig.PointType Type;
  public WeaponPointType WeaponPoint;
  public TPSData.PointType Point;
  public bool dynmicAttackPoint;

  public Vector3 GetPoint(BeObject beObject)
  {
    if (this.dynmicAttackPoint)
      return beObject.GetBeObjectPos();
    switch (this.Type)
    {
      case PointConfig.PointType.BeUnit:
        return beObject.GetPointPos(this.Point);
      case PointConfig.PointType.Weapon:
        return beObject.GetBeObjectPos();
      case PointConfig.PointType.Character:
        return Singleton<GameGlobalManager>.GetInstance().Character.GetPointPos(this.Point);
      default:
        return Vector3.zero;
    }
  }

  public GameObject GetPointObject(BeObject beObject)
  {
    if (this.dynmicAttackPoint)
      return beObject.GetBeObjectGameObject();
    switch (this.Type)
    {
      case PointConfig.PointType.BeUnit:
        return beObject.GetPointGameObject(this.Point);
      case PointConfig.PointType.Weapon:
        return beObject.GetBeObjectGameObject();
      case PointConfig.PointType.Character:
        return Singleton<GameGlobalManager>.GetInstance().Character.GetPointGameObject(this.Point);
      default:
        return (GameObject) null;
    }
  }

  public enum PointType
  {
    BeUnit,
    Weapon,
    Character,
  }
}
