// Decompiled with JetBrains decompiler
// Type: CommonCameraShakerComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.Character;
using TPS.RunTime;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class CommonCameraShakerComponent : CommonComponentBase
{
  public SharedPInt ResID;
  public SharedPBool Override;
  public AnimationCurve AngleCurve;
  public AnimationCurve DistanceCurve;

  public override void EditorInit() => this.ResID = SharedPInt.Acquire();

  public override void OnAwake(int uid)
  {
    this.ResID?.SafeSetReferenceID(uid);
    this.Override?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonCameraShakerComponent cameraShakerComponent = ReferencePool.Acquire<CommonCameraShakerComponent>();
    cameraShakerComponent.ResID = this.ResID?.Copy();
    cameraShakerComponent.Override = this.Override?.Copy();
    cameraShakerComponent.AngleCurve = this.AngleCurve;
    cameraShakerComponent.DistanceCurve = this.DistanceCurve;
    return (IComponent) cameraShakerComponent;
  }

  public override void Clear()
  {
    SharedPInt resId = this.ResID;
    if (resId != null)
      ((IReference) resId).Release();
    SharedPBool reference = this.Override;
    if (reference == null)
      return;
    ((IReference) reference).Release();
  }

  public override bool OnEnter()
  {
    if (this.Caster is CharacterUnit caster && caster.IsNetworkedPlayer() || this.ResID == null)
      return false;
    int num = this.ResID.Value;
    if (num <= 0)
      return false;
    SharedPBool sharedPbool = this.Override;
    if ((sharedPbool != null ? (sharedPbool.Value ? 1 : 0) : 0) != 0 && this.AngleCurve != null && this.DistanceCurve != null)
    {
      float magnitudeByType = this.GetMagnitudeByType(this.Type);
      if ((double) magnitudeByType == 0.0)
        return false;
      CameraManager.CameraShake(num, magnitudeByType);
    }
    else
      CameraManager.CameraShake(num);
    return true;
  }

  private float GetMagnitudeByType(ComponentType type)
  {
    float magnitudeByType;
    switch (type)
    {
      case ComponentType.Entity:
        magnitudeByType = this.GetEntityMagnitude();
        break;
      case ComponentType.SKill:
        magnitudeByType = this.GetEnemyMagnitude();
        break;
      default:
        magnitudeByType = 0.0f;
        break;
    }
    return magnitudeByType;
  }

  private float GetEntityMagnitude()
  {
    return this.Owner is EntityUnit owner ? this.CalculateMagnitude(owner.OriginalCreator, owner.beObject.GetPointPos(TPSData.PointType.chest)) : 0.0f;
  }

  private float GetEnemyMagnitude()
  {
    return this.Caster is EnemyUnit caster ? this.CalculateMagnitude((BeUnit) caster, caster.beObject.GetPointPos(TPSData.PointType.chest)) : 0.0f;
  }

  private float CalculateMagnitude(BeUnit beUnit, Vector3 targetPosition)
  {
    ILookSource lookSource = Singleton<CameraManager>.GetInstance().LookSource;
    if (lookSource == null || !(bool) (Object) lookSource.Transform || (Object) beUnit?.beObject == (Object) null)
      return 0.0f;
    float a1 = Mathf.Abs(Vector3.Angle(Utility.CrossDirection(), beUnit.beObject.GetPointPos(TPSData.PointType.chest) - lookSource.Transform.position));
    Keyframe[] keys1 = this.AngleCurve.keys;
    int time1 = (int) keys1[keys1.Length - 1].time;
    double a2 = (double) this.AngleCurve.Evaluate((float) Mathf.Min((int) a1, time1));
    Vector3 position = Singleton<CharacterManager>.GetInstance().CharacterObj.transform.position;
    int a3 = (int) Vector3.Distance(targetPosition, position);
    Keyframe[] keys2 = this.DistanceCurve.keys;
    int time2 = (int) keys2[keys2.Length - 1].time;
    double b = (double) this.DistanceCurve.Evaluate((float) Mathf.Min(a3, time2));
    return Mathf.Max((float) a2, (float) b);
  }

  public override bool OnExit() => true;
}
