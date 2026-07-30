// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EnemyCameraShake_VFX
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using TPSData;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EnemyCameraShake_VFX : CameraShake_VFX
{
  public AnimationCurve AngleCurve;
  public AnimationCurve DistanceCurve;

  public override void TakeEffect(GameObject ownerObj, float speed = 1f)
  {
    if (ownerObj.TryGetBeUnit() is EnemyUnit beUnit)
    {
      ILookSource lookSource = Singleton<CameraManager>.GetInstance().LookSource;
      if (lookSource == null || !(bool) (Object) lookSource.Transform)
        return;
      int time1 = (int) math.abs(Vector3.Angle(Utility.CrossDirection(), beUnit.beObject.GetPointPos(PointType.chest) - lookSource.Transform.position));
      Keyframe[] keys1 = this.AngleCurve.keys;
      int time2 = (int) keys1[keys1.Length - 1].time;
      if (time1 > time2)
        time1 = time2;
      float a = this.AngleCurve.Evaluate((float) time1);
      Debug.LogError((object) $"angle{time1} value1{a}");
      int time3 = (int) (beUnit.beObject.GetPointPos(PointType.chest) - Singleton<CharacterManager>.GetInstance().CharacterObj.transform.position).magnitude;
      Keyframe[] keys2 = this.DistanceCurve.keys;
      int time4 = (int) keys2[keys2.Length - 1].time;
      if (time3 > time4)
        time3 = time4;
      float b = this.DistanceCurve.Evaluate((float) time3);
      Debug.LogError((object) $"intDistance{time3} value2 {b}");
      this._magnitude = Mathf.Max(a, b);
    }
    base.TakeEffect(ownerObj, speed);
  }
}
