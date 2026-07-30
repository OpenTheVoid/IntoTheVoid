// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SpawnerBeUnit.CreateSummonedBeUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.SpawnerBeUnit;

public class CreateSummonedBeUnit : CreateSingleBeUnit
{
  public SharedPFloat StartScale;
  public SharedPFloat Number;
  public SharedParams[] sourceParamsList;

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.StartScale?.SafeSetReferenceID(uid);
    SharedParams[] sourceParamsList = this.sourceParamsList;
    if (sourceParamsList != null)
      sourceParamsList.SafeSetReferenceID(uid);
    this.StartScale?.SafeSetReferenceID(uid);
    this.Number?.SafeSetReferenceID(uid);
  }

  public override ICreateBeUnit Copy()
  {
    CreateSummonedBeUnit com = ReferencePool.Acquire<CreateSummonedBeUnit>();
    this.CopySelf((CreateSingleBeUnit) com);
    com.StartScale = this.StartScale?.Copy();
    CreateSummonedBeUnit createSummonedBeUnit = com;
    SharedParams[] sourceParamsList = this.sourceParamsList;
    SharedParams[] sharedParamsArray = sourceParamsList != null ? sourceParamsList.Copy() : (SharedParams[]) null;
    createSummonedBeUnit.sourceParamsList = sharedParamsArray;
    com.StartScale = this.StartScale?.Copy();
    com.Number = this.Number?.Copy();
    return (ICreateBeUnit) com;
  }

  public override void Clear()
  {
    base.Clear();
    SharedPFloat startScale1 = this.StartScale;
    if (startScale1 != null)
      ((IReference) startScale1).Release();
    SharedParams[] sourceParamsList = this.sourceParamsList;
    if (sourceParamsList != null)
      sourceParamsList.Release();
    SharedPFloat startScale2 = this.StartScale;
    if (startScale2 != null)
      ((IReference) startScale2).Release();
    SharedPFloat number = this.Number;
    if (number == null)
      return;
    ((IReference) number).Release();
  }

  public override BeUnit Create(BeUnit caster)
  {
    IBeUnitSpawnerPos startPos = this.StartPos;
    Vector3 bornPos = startPos != null ? startPos.GetPos() : Vector3.zero;
    IBeUnitSpawnerRot startRot = this.StartRot;
    Quaternion rot = startRot != null ? startRot.GetRot() : Quaternion.identity;
    float? nullable1 = this.StartScale?.GetValue();
    Vector3 one = Vector3.one;
    Vector3 scale = (nullable1.HasValue ? new Vector3?((nullable1 ?? default) * one) : new Vector3?()) ?? Vector3.one;
    SharedParams[] sourceParamsList = this.sourceParamsList;
    SharedParams[] paramsList = sourceParamsList != null ? sourceParamsList.Copy() : (SharedParams[]) null;
    BeUnit summonedUnit = this.CreateSummonedUnit(bornPos, rot, scale, this.GetCreator(caster), paramsList);
    SharedPFloat number = this.Number;
    if ((number != null ? ((double) number.GetValue() > 1.0 ? 1 : 0) : 0) != 0)
    {
      int num1 = 1;
      while (true)
      {
        double num2 = (double) num1;
        float? nullable2 = this.Number?.GetValue();
        double valueOrDefault = (double) (nullable2 ?? default);
        if (num2 < valueOrDefault & nullable2.HasValue)
        {
          summonedUnit = this.CreateSummonedUnit(bornPos, rot, scale, this.GetCreator(caster), paramsList);
          ++num1;
        }
        else
          break;
      }
    }
    return summonedUnit;
  }

  public BeUnit CreateSummonedUnit(
    Vector3 bornPos,
    Quaternion rot,
    Vector3 scale,
    BeUnit caster,
    SharedParams[] paramsList)
  {
    return (BeUnit) Singleton<SummonedManager>.GetInstance().Create(this.LevelShtID.Value, bornPos, rot, scale, this.GetCreator(caster), (CreateBeObjectSuccessCallback) (beObject =>
    {
      if (!(beObject.beUnit is SummonedUnit beUnit2))
        return;
      beUnit2.LinkEntityDestParamsArray = paramsList;
      beUnit2.SetBeUnitCampNotNormal(caster.BeUnitCamp);
    }));
  }
}
