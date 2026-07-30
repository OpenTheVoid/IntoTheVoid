// Decompiled with JetBrains decompiler
// Type: CommonGetFloorNormalVectorByPositionComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.Game;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonGetFloorNormalVectorByPositionComponent : CommonComponentBase
{
  public CommonGetFloorNormalVectorByPositionComponent.IPosition _transform;
  public SharedPFloat upDistance;
  public SharedPFloat distance;
  public SharedPVector3 normalVector;
  public SharedPVector3 gradientVector;
  private LayerMask layers = (LayerMask) (1 << LayerManager.MovingPlatform | 1 << LayerManager.Wall | 1 << LayerManager.InteractiveObject);

  public override void EditorInit()
  {
    this.upDistance = SharedPFloat.Acquire();
    this.distance = SharedPFloat.Acquire();
    this.normalVector = SharedPVector3.Acquire();
    this.gradientVector = SharedPVector3.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this._transform?.SafeSetReferenceID(uid);
    this.distance?.SafeSetReferenceID(uid);
    this.normalVector?.SafeSetReferenceID(uid);
    this.gradientVector?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetFloorNormalVectorByPositionComponent positionComponent = ReferencePool.Acquire<CommonGetFloorNormalVectorByPositionComponent>();
    positionComponent._transform = this._transform.Copy();
    positionComponent.upDistance = this.upDistance?.Copy();
    positionComponent.distance = this.distance?.Copy();
    positionComponent.normalVector = this.normalVector?.Copy();
    positionComponent.gradientVector = this.gradientVector?.Copy();
    return (IComponent) positionComponent;
  }

  public override void Clear()
  {
    CommonGetFloorNormalVectorByPositionComponent.IPosition transform = this._transform;
    if (transform != null)
      ((IReference) transform).Release();
    SharedPFloat upDistance = this.upDistance;
    if (upDistance != null)
      ((IReference) upDistance).Release();
    SharedPFloat distance = this.distance;
    if (distance != null)
      ((IReference) distance).Release();
    SharedPVector3 normalVector = this.normalVector;
    if (normalVector != null)
      ((IReference) normalVector).Release();
    SharedPVector3 gradientVector = this.gradientVector;
    if (gradientVector == null)
      return;
    ((IReference) gradientVector).Release();
  }

  public override bool OnEnter()
  {
    if (this._transform == null)
      return false;
    Vector3 vector3_1 = this._transform.Position();
    SharedPFloat upDistance = this.upDistance;
    float y = upDistance != null ? upDistance.Value : 0.0f;
    SharedPFloat distance = this.distance;
    float maxDistance = distance != null ? distance.Value : 0.0f + y;
    Vector3 vector3_2 = vector3_1 + new Vector3(0.0f, y, 0.1f);
    Vector3 vector3_3 = vector3_1 + new Vector3(0.1f, y, -0.1f);
    Vector3 vector3_4 = vector3_1 + new Vector3(-0.1f, y, -0.1f);
    RaycastHit hitInfo1;
    bool flag1 = Physics.Raycast(vector3_2, Vector3.down, out hitInfo1, maxDistance, (int) this.layers, QueryTriggerInteraction.Ignore);
    RaycastHit hitInfo2;
    bool flag2 = Physics.Raycast(vector3_3, Vector3.down, out hitInfo2, maxDistance, (int) this.layers, QueryTriggerInteraction.Ignore);
    RaycastHit hitInfo3;
    bool flag3 = Physics.Raycast(vector3_4, Vector3.down, out hitInfo3, maxDistance, (int) this.layers, QueryTriggerInteraction.Ignore);
    Debug.DrawLine(vector3_2, flag1 ? hitInfo1.point : vector3_2 + Vector3.down * maxDistance, Color.green, 1f);
    Debug.DrawLine(vector3_3, flag2 ? hitInfo2.point : vector3_3 + Vector3.down * maxDistance, Color.green, 1f);
    Debug.DrawLine(vector3_4, flag3 ? hitInfo3.point : vector3_4 + Vector3.down * maxDistance, Color.green, 1f);
    if (!(flag1 & flag2 & flag3))
      return false;
    Vector3 normalized1 = Vector3.Cross(hitInfo2.point - hitInfo1.point, hitInfo3.point - hitInfo1.point).normalized;
    if ((double) normalized1.y < 0.0)
      normalized1 *= -1f;
    this.normalVector?.SetValue(normalized1);
    Vector3 vector3_5 = Vector3.Cross(normalized1, Vector3.up);
    Vector3 normalized2 = vector3_5.normalized;
    vector3_5 = Vector3.Cross(normalized1, normalized2);
    Vector3 normalized3 = vector3_5.normalized;
    if ((double) normalized3.y < 0.0)
      normalized3 *= -1f;
    this.gradientVector?.SetValue(normalized3);
    return true;
  }

  public override bool OnExit() => true;

  public interface IPosition : 
    IDynamicReference,
    IDynamicCopy<CommonGetFloorNormalVectorByPositionComponent.IPosition>,
    IReference
  {
    Vector3 Position();
  }

  public class BeUnitPosition : 
    CommonGetFloorNormalVectorByPositionComponent.IPosition,
    IDynamicReference,
    IDynamicCopy<CommonGetFloorNormalVectorByPositionComponent.IPosition>,
    IReference
  {
    public SharedPBeUnit beUnit;

    public void SafeSetReferenceID(int uid) => this.beUnit?.SafeSetReferenceID(uid);

    public CommonGetFloorNormalVectorByPositionComponent.IPosition Copy()
    {
      CommonGetFloorNormalVectorByPositionComponent.BeUnitPosition beUnitPosition = ReferencePool.Acquire<CommonGetFloorNormalVectorByPositionComponent.BeUnitPosition>();
      beUnitPosition.beUnit = this.beUnit?.Copy();
      return (CommonGetFloorNormalVectorByPositionComponent.IPosition) beUnitPosition;
    }

    public void Clear()
    {
      SharedPBeUnit beUnit = this.beUnit;
      if (beUnit == null)
        return;
      ((IReference) beUnit).Release();
    }

    public Vector3 Position() => this.beUnit?.Value?.beObject.transform.position ?? Vector3.zero;
  }

  public interface IVector3 : 
    CommonGetFloorNormalVectorByPositionComponent.IPosition,
    IDynamicReference,
    IDynamicCopy<CommonGetFloorNormalVectorByPositionComponent.IPosition>,
    IReference
  {
  }

  public class Vector3Position : 
    CommonGetFloorNormalVectorByPositionComponent.IVector3,
    CommonGetFloorNormalVectorByPositionComponent.IPosition,
    IDynamicReference,
    IDynamicCopy<CommonGetFloorNormalVectorByPositionComponent.IPosition>,
    IReference
  {
    public SharedPVector3 pos;

    public void SafeSetReferenceID(int uid) => this.pos?.SafeSetReferenceID(uid);

    public CommonGetFloorNormalVectorByPositionComponent.IPosition Copy()
    {
      CommonGetFloorNormalVectorByPositionComponent.Vector3Position vector3Position = ReferencePool.Acquire<CommonGetFloorNormalVectorByPositionComponent.Vector3Position>();
      vector3Position.pos = this.pos?.Copy();
      return (CommonGetFloorNormalVectorByPositionComponent.IPosition) vector3Position;
    }

    public void Clear() => ((IReference) this.pos).Release();

    public Vector3 Position()
    {
      SharedPVector3 pos = this.pos;
      return pos == null ? Vector3.zero : pos.Value;
    }
  }

  public class XYZPosition : 
    CommonGetFloorNormalVectorByPositionComponent.IVector3,
    CommonGetFloorNormalVectorByPositionComponent.IPosition,
    IDynamicReference,
    IDynamicCopy<CommonGetFloorNormalVectorByPositionComponent.IPosition>,
    IReference
  {
    public SharedPFloat x;
    public SharedPFloat y;
    public SharedPFloat z;

    public void SafeSetReferenceID(int uid)
    {
      this.x?.SafeSetReferenceID(uid);
      this.y?.SafeSetReferenceID(uid);
      this.z?.SafeSetReferenceID(uid);
    }

    public CommonGetFloorNormalVectorByPositionComponent.IPosition Copy()
    {
      CommonGetFloorNormalVectorByPositionComponent.XYZPosition xyzPosition = ReferencePool.Acquire<CommonGetFloorNormalVectorByPositionComponent.XYZPosition>();
      xyzPosition.x = this.x?.Copy();
      xyzPosition.y = this.y?.Copy();
      xyzPosition.z = this.z?.Copy();
      return (CommonGetFloorNormalVectorByPositionComponent.IPosition) xyzPosition;
    }

    public void Clear()
    {
      ((IReference) this.x).Release();
      ((IReference) this.y).Release();
      ((IReference) this.z).Release();
    }

    public Vector3 Position()
    {
      SharedPFloat x1 = this.x;
      double x2 = x1 != null ? (double) x1.Value : 0.0;
      SharedPFloat y1 = this.y;
      double y2 = y1 != null ? (double) y1.Value : 0.0;
      SharedPFloat z1 = this.z;
      double z2 = z1 != null ? (double) z1.Value : 0.0;
      return new Vector3((float) x2, (float) y2, (float) z2);
    }
  }
}
