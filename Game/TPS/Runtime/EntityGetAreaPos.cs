// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityGetAreaPos
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime.Map;
using TPS.Spawner;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityGetAreaPos : EntityGetStartPosBase
{
  public SharedPString AreaName;

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.AreaName?.SafeSetReferenceID(uid);
  }

  public override IEntityGetStartPos Copy()
  {
    EntityGetAreaPos entityGetAreaPos = ReferencePool.Acquire<EntityGetAreaPos>();
    entityGetAreaPos.AreaName = this.AreaName?.Copy();
    return (IEntityGetStartPos) entityGetAreaPos;
  }

  public override Vector3 GetPos()
  {
    string areaName = this.AreaName?.Value ?? "";
    if (string.IsNullOrEmpty(areaName))
      LogManager.LogError($"{this._excelID}根据Area获取位置失败!areaName 为空!");
    Vector3 zero = Vector3.zero;
    Singleton<RORSpawnManager>.instance.GetSpawnerPosByArea((AreaCtrlInter) Singleton<MapManager>.instance.activeRoom.areaCtrl, areaName, ref zero);
    return zero;
  }

  public override void Clear()
  {
    SharedPString areaName = this.AreaName;
    if (areaName == null)
      return;
    ((IReference) areaName).Release();
  }
}
