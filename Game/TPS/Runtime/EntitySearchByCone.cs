// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntitySearchByCone
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntitySearchByCone : 
  ITrackSearchCondition,
  IDynamicParams<ITrackSearchCondition>,
  IDynamicReference,
  IDynamicCopy<ITrackSearchCondition>,
  IReference,
  IDynamicEditorInit
{
  public SharedPFloat Angle;
  public SharedPFloat Distance;
  public SharedPBool Reverse;

  public void SafeSetReferenceID(int uid)
  {
    this.Angle?.SafeSetReferenceID(uid);
    this.Distance?.SafeSetReferenceID(uid);
    this.Reverse?.SafeSetReferenceID(uid);
  }

  public ITrackSearchCondition Copy()
  {
    EntitySearchByCone entitySearchByCone = ReferencePool.Acquire<EntitySearchByCone>();
    entitySearchByCone.Angle = this.Angle?.Copy();
    entitySearchByCone.Distance = this.Distance?.Copy();
    entitySearchByCone.Reverse = this.Reverse?.Copy();
    return (ITrackSearchCondition) entitySearchByCone;
  }

  public void Clear()
  {
    SharedPFloat angle = this.Angle;
    if (angle != null)
      ((IReference) angle).Release();
    SharedPFloat distance = this.Distance;
    if (distance != null)
      ((IReference) distance).Release();
    SharedPBool reverse = this.Reverse;
    if (reverse == null)
      return;
    ((IReference) reverse).Release();
  }

  public bool CanSearch(Transform entity, Vector3 targetPos)
  {
    if ((Object) entity == (Object) null)
      return false;
    float num1 = 0.0f;
    if (this.Angle != null)
      num1 = this.Angle.Value;
    float num2 = 0.0f;
    if (this.Distance != null)
      num2 = this.Distance.Value;
    SharedPBool reverse = this.Reverse;
    int num3 = reverse != null ? (reverse.GetValue() ? 1 : 0) : 0;
    Vector3 position = entity.position;
    Vector3 to = targetPos - position;
    double num4 = (double) Vector3.Angle(entity.forward, to);
    float num5 = Vector3.Distance(targetPos, position);
    double num6 = (double) num1;
    bool flag = num4 <= num6 && (double) num5 < (double) num2;
    return num3 == 0 ? flag : !flag;
  }

  public void EditorInit()
  {
  }
}
