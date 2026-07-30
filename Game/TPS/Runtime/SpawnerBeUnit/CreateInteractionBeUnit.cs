// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SpawnerBeUnit.CreateInteractionBeUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.SpawnerBeUnit;

public class CreateInteractionBeUnit : CreateSingleBeUnit
{
  public SharedParams[] sourceParamsList;

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    SharedParams[] sourceParamsList = this.sourceParamsList;
    if (sourceParamsList == null)
      return;
    sourceParamsList.SafeSetReferenceID(uid);
  }

  public override ICreateBeUnit Copy()
  {
    CreateInteractionBeUnit com = ReferencePool.Acquire<CreateInteractionBeUnit>();
    this.CopySelf((CreateSingleBeUnit) com);
    CreateInteractionBeUnit interactionBeUnit = com;
    SharedParams[] sourceParamsList = this.sourceParamsList;
    SharedParams[] sharedParamsArray = sourceParamsList != null ? sourceParamsList.Copy() : (SharedParams[]) null;
    interactionBeUnit.sourceParamsList = sharedParamsArray;
    return (ICreateBeUnit) com;
  }

  public override void Clear()
  {
    base.Clear();
    SharedParams[] sourceParamsList = this.sourceParamsList;
    if (sourceParamsList == null)
      return;
    sourceParamsList.Release();
  }

  public override BeUnit Create(BeUnit caster)
  {
    IBeUnitSpawnerPos startPos = this.StartPos;
    Vector3 bornPos = startPos != null ? startPos.GetPos() : Vector3.zero;
    IBeUnitSpawnerRot startRot = this.StartRot;
    Quaternion rot = startRot != null ? startRot.GetRot() : Quaternion.identity;
    InteractiveUnit interactiveUnit = Singleton<InteractiveManager>.GetInstance().Create(this.LevelShtID.Value, bornPos, rot, (object) this.GetCreator(caster));
    SharedParams[] sourceParamsList = this.sourceParamsList;
    interactiveUnit.LinkEntityDestParamsArray = sourceParamsList != null ? sourceParamsList.Copy() : (SharedParams[]) null;
    return (BeUnit) interactiveUnit;
  }
}
