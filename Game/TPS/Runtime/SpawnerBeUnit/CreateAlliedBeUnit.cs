// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SpawnerBeUnit.CreateAlliedBeUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.SpawnerBeUnit;

public class CreateAlliedBeUnit : CreateSingleBeUnit
{
  public override void SafeSetReferenceID(int uid) => base.SafeSetReferenceID(uid);

  public override ICreateBeUnit Copy()
  {
    CreateAlliedBeUnit com = ReferencePool.Acquire<CreateAlliedBeUnit>();
    this.CopySelf((CreateSingleBeUnit) com);
    return (ICreateBeUnit) com;
  }

  public override void Clear() => base.Clear();

  public override BeUnit Create(BeUnit caster)
  {
    IBeUnitSpawnerPos startPos = this.StartPos;
    Vector3 bornPos = startPos != null ? startPos.GetPos() : Vector3.zero;
    IBeUnitSpawnerRot startRot = this.StartRot;
    Quaternion rot = startRot != null ? startRot.GetRot() : Quaternion.identity;
    return (BeUnit) Singleton<AlliedManager>.GetInstance().Create(this.LevelShtID.Value, bornPos, rot, this.GetCreator(caster));
  }
}
