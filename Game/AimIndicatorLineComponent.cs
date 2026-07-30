// Decompiled with JetBrains decompiler
// Type: AimIndicatorLineComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DrawSystem;
using GameFramework;
using MEC;
using Opsive.UltimateCharacterController.Game;
using System;
using System.Runtime.CompilerServices;

using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Skill;
using TPS.RunTime.Tools;
using TPSData;
using TPSFramework;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class AimIndicatorLineComponent : SkillComponentBase
{
  public AimIndicatorLineComponent.IAimIndicatorBase[] aimIndicatorBaseList;

  public override void OnAwake(int uid)
  {
    AimIndicatorLineComponent.IAimIndicatorBase[] indicatorBaseList = this.aimIndicatorBaseList;
    if (indicatorBaseList == null)
      return;
    indicatorBaseList.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    AimIndicatorLineComponent indicatorLineComponent = ReferencePool.Acquire<AimIndicatorLineComponent>();
    AimIndicatorLineComponent.IAimIndicatorBase[] indicatorBaseList = this.aimIndicatorBaseList;
    indicatorLineComponent.aimIndicatorBaseList = indicatorBaseList != null ? indicatorBaseList.Copy() : (AimIndicatorLineComponent.IAimIndicatorBase[]) null;
    return (IComponent) indicatorLineComponent;
  }

  public override void Clear()
  {
    AimIndicatorLineComponent.IAimIndicatorBase[] indicatorBaseList = this.aimIndicatorBaseList;
    if (indicatorBaseList == null)
      return;
    indicatorBaseList.Release();
  }

  public override bool OnEnter()
  {
    foreach (AimIndicatorLineComponent.IAimIndicatorBase aimIndicatorBase in this.aimIndicatorBaseList)
      aimIndicatorBase?.OnEnter(this);
    return true;
  }

  public override bool OnExit()
  {
    foreach (AimIndicatorLineComponent.IAimIndicatorBase aimIndicatorBase in this.aimIndicatorBaseList)
      aimIndicatorBase?.OnExit(this);
    return true;
  }

  public interface IAimIndicatorBase : 
    IDynamicReference,
    IDynamicCopy<AimIndicatorLineComponent.IAimIndicatorBase>,
    IReference
  {
    void OnEnter(AimIndicatorLineComponent com);

    void OnExit(AimIndicatorLineComponent com);
  }

  public interface IAimIndicatorLineBase : 
    AimIndicatorLineComponent.IAimIndicatorBase,
    IDynamicReference,
    IDynamicCopy<AimIndicatorLineComponent.IAimIndicatorBase>,
    IReference
  {
  }

  public class AimIndicatorCustomLine : 
    AimIndicatorLineComponent.IAimIndicatorLineBase,
    AimIndicatorLineComponent.IAimIndicatorBase,
    IDynamicReference,
    IDynamicCopy<AimIndicatorLineComponent.IAimIndicatorBase>,
    IReference
  {
    public SharedPVector3 mStart;
    public SharedPVector3 mTarget;
    public SharedPFloat mWidthMult;
    public SharedPInt materialID;
    public int mSplineID;
    public SharedPFloat mTargetAnchor;
    public SharedPFloat mRotZ;
    public SharedPFloat mXYScale;

    public void SafeSetReferenceID(int uid)
    {
      this.mStart?.SafeSetReferenceID(uid);
      this.mTarget?.SafeSetReferenceID(uid);
      this.mWidthMult?.SafeSetReferenceID(uid);
      this.materialID?.SafeSetReferenceID(uid);
      this.mTargetAnchor?.SafeSetReferenceID(uid);
      this.mRotZ?.SafeSetReferenceID(uid);
      this.mXYScale?.SafeSetReferenceID(uid);
    }

    public AimIndicatorLineComponent.IAimIndicatorBase Copy()
    {
      AimIndicatorLineComponent.AimIndicatorCustomLine indicatorCustomLine = ReferencePool.Acquire<AimIndicatorLineComponent.AimIndicatorCustomLine>();
      indicatorCustomLine.mStart = this.mStart?.Copy();
      indicatorCustomLine.mTarget = this.mTarget?.Copy();
      indicatorCustomLine.mWidthMult = this.mWidthMult?.Copy();
      indicatorCustomLine.materialID = this.materialID?.Copy();
      indicatorCustomLine.mSplineID = this.mSplineID;
      indicatorCustomLine.mTargetAnchor = this.mTargetAnchor?.Copy();
      indicatorCustomLine.mRotZ = this.mRotZ?.Copy();
      indicatorCustomLine.mXYScale = this.mXYScale?.Copy();
      return (AimIndicatorLineComponent.IAimIndicatorBase) indicatorCustomLine;
    }

    public void Clear()
    {
      SharedPVector3 mStart = this.mStart;
      if (mStart != null)
        ((IReference) mStart).Release();
      SharedPVector3 mTarget = this.mTarget;
      if (mTarget != null)
        ((IReference) mTarget).Release();
      SharedPFloat mWidthMult = this.mWidthMult;
      if (mWidthMult != null)
        ((IReference) mWidthMult).Release();
      SharedPInt materialId = this.materialID;
      if (materialId != null)
        ((IReference) materialId).Release();
      SharedPFloat mTargetAnchor = this.mTargetAnchor;
      if (mTargetAnchor != null)
        ((IReference) mTargetAnchor).Release();
      SharedPFloat mRotZ = this.mRotZ;
      if (mRotZ != null)
        ((IReference) mRotZ).Release();
      SharedPFloat mXyScale = this.mXYScale;
      if (mXyScale == null)
        return;
      ((IReference) mXyScale).Release();
    }

    public void OnEnter(AimIndicatorLineComponent com)
    {
      SkillUnitBase mSkillUnit = com.m_SkillUnit;
      int mSplineId = this.mSplineID;
      Vector3 startPos = this.mStart.Value;
      Vector3 targetPos = this.mTarget.Value;
      double anchor = (double) this.mTargetAnchor.Value;
      double rotZ = (double) this.mRotZ.Value;
      double xyScale = (double) this.mXYScale.Value;
      double trajWidth = (double) this.mWidthMult.Value;
      SharedPInt materialId = this.materialID;
      int materialID = materialId != null ? materialId.GetValue() : 61230580;
      mSkillUnit.UpdateTrajectoryInfo(mSplineId, startPos, targetPos, (float) anchor, (float) rotZ, (float) xyScale, (float) trajWidth, materialID);
    }

    public void OnExit(AimIndicatorLineComponent com) => com.m_SkillUnit.Reset();
  }

  public class AimIndicatorParabola : 
    AimIndicatorLineComponent.IAimIndicatorLineBase,
    AimIndicatorLineComponent.IAimIndicatorBase,
    IDynamicReference,
    IDynamicCopy<AimIndicatorLineComponent.IAimIndicatorBase>,
    IReference
  {
    public SharedPVector3 mStart;
    public SharedPVector3 mTarget;
    public SharedPFloat mWidthMult;
    public SharedPInt materialID;
    public SharedPFloat mAngle;
    public SharedPFloat mGravity;

    public void SafeSetReferenceID(int uid)
    {
      this.mStart?.SafeSetReferenceID(uid);
      this.mTarget?.SafeSetReferenceID(uid);
      this.mWidthMult?.SafeSetReferenceID(uid);
      this.materialID?.SafeSetReferenceID(uid);
      this.mAngle?.SafeSetReferenceID(uid);
      this.mGravity?.SafeSetReferenceID(uid);
    }

    public AimIndicatorLineComponent.IAimIndicatorBase Copy()
    {
      AimIndicatorLineComponent.AimIndicatorParabola indicatorParabola = ReferencePool.Acquire<AimIndicatorLineComponent.AimIndicatorParabola>();
      indicatorParabola.mStart = this.mStart?.Copy();
      indicatorParabola.mTarget = this.mTarget?.Copy();
      indicatorParabola.mWidthMult = this.mWidthMult?.Copy();
      indicatorParabola.materialID = this.materialID?.Copy();
      indicatorParabola.mAngle = this.mAngle?.Copy();
      indicatorParabola.mGravity = this.mGravity?.Copy();
      return (AimIndicatorLineComponent.IAimIndicatorBase) indicatorParabola;
    }

    public void Clear()
    {
      SharedPVector3 mStart = this.mStart;
      if (mStart != null)
        ((IReference) mStart).Release();
      SharedPVector3 mTarget = this.mTarget;
      if (mTarget != null)
        ((IReference) mTarget).Release();
      SharedPFloat mWidthMult = this.mWidthMult;
      if (mWidthMult != null)
        ((IReference) mWidthMult).Release();
      SharedPInt materialId = this.materialID;
      if (materialId != null)
        ((IReference) materialId).Release();
      SharedPFloat mAngle = this.mAngle;
      if (mAngle != null)
        ((IReference) mAngle).Release();
      SharedPFloat mGravity = this.mGravity;
      if (mGravity == null)
        return;
      ((IReference) mGravity).Release();
    }

    public void OnEnter(AimIndicatorLineComponent com)
    {
      if (this.mStart == null || this.mTarget == null || this.mAngle == null)
        return;
      float num = this.AngleInputValidate(this.mStart.GetValue(), this.mTarget.GetValue(), this.mAngle.GetValue());
      SkillUnitBase mSkillUnit = com.m_SkillUnit;
      Vector3 startPos = this.mStart.Value;
      Vector3 targetPos = this.mTarget.Value;
      double angle = (double) num;
      double gravity = (double) this.mGravity.Value;
      double parabolaWidth = (double) this.mWidthMult.Value;
      SharedPInt materialId = this.materialID;
      int materialID = materialId != null ? materialId.GetValue() : 61230580;
      mSkillUnit.UpdateParabolaInfo(startPos, targetPos, (float) angle, (float) gravity, (float) parabolaWidth, materialID);
    }

    public void OnExit(AimIndicatorLineComponent com) => com.m_SkillUnit.Reset();

    private float AngleInputValidate(Vector3 start, Vector3 end, float angle)
    {
      if ((double) angle == 90.0)
        angle = 89f;
      if ((double) angle == -90.0)
        angle = -89f;
      Vector3 vector3 = end - start;
      float y = vector3.y;
      float num1 = Mathf.Sqrt((float) ((double) vector3.x * (double) vector3.x + (double) vector3.z * (double) vector3.z));
      float num2 = Mathf.Tan(angle * ((float) Math.PI / 180f));
      return (double) y - (double) num2 * (double) num1 < 0.0 ? angle : (float) ((double) Mathf.Atan(y / num1) * 57.295780181884766 + 1.0);
    }
  }

  public interface IAimIndicatorAreaBase : 
    AimIndicatorLineComponent.IAimIndicatorBase,
    IDynamicReference,
    IDynamicCopy<AimIndicatorLineComponent.IAimIndicatorBase>,
    IReference
  {
  }

  public class AimIndicatorSphere : 
    AimIndicatorLineComponent.IAimIndicatorAreaBase,
    AimIndicatorLineComponent.IAimIndicatorBase,
    IDynamicReference,
    IDynamicCopy<AimIndicatorLineComponent.IAimIndicatorBase>,
    IReference
  {
    public SharedPVector3 mStart;
    public SharedPFloat mDiameter;
    public SharedPInt materialID;
    private DrawSystemMesh sphere;
    private CoroutineHandle killHandle;

    public void SafeSetReferenceID(int uid)
    {
      this.mStart?.SafeSetReferenceID(uid);
      this.mDiameter?.SafeSetReferenceID(uid);
      this.materialID?.SafeSetReferenceID(uid);
    }

    public AimIndicatorLineComponent.IAimIndicatorBase Copy()
    {
      AimIndicatorLineComponent.AimIndicatorSphere aimIndicatorSphere = ReferencePool.Acquire<AimIndicatorLineComponent.AimIndicatorSphere>();
      aimIndicatorSphere.mStart = this.mStart?.Copy();
      aimIndicatorSphere.mDiameter = this.mDiameter?.Copy();
      aimIndicatorSphere.materialID = this.materialID?.Copy();
      return (AimIndicatorLineComponent.IAimIndicatorBase) aimIndicatorSphere;
    }

    public void Clear()
    {
      SharedPVector3 mStart = this.mStart;
      if (mStart != null)
        ((IReference) mStart).Release();
      SharedPFloat mDiameter = this.mDiameter;
      if (mDiameter != null)
        ((IReference) mDiameter).Release();
      SharedPInt materialId = this.materialID;
      if (materialId == null)
        return;
      ((IReference) materialId).Release();
    }

    public void OnEnter(AimIndicatorLineComponent com)
    {
      if (this.mStart == null || this.mDiameter == null)
        return;
      Vector3 position = this.mStart.GetValue();
      if (this.sphere != null)
      {
        this.sphere.obj.transform.position = position;
      }
      else
      {
        float radius = this.mDiameter.GetValue() / 2f;
        this.sphere = DrawInGame.DrawSphere(position, radius, DrawType.Outline, Color.gray);
        string path = "";
        SharedPInt materialId = this.materialID;
        if (ResourceSheetMananger.GetPath(materialId != null ? materialId.GetValue() : 61230590, ref path))
          ResourceManager.LoadAsset<Material>(AssetPathUtility.GetMaterialAsset(path), (CallBack<Material>) (material =>
          {
            if (!((UnityEngine.Object) this.sphere?.obj != (UnityEngine.Object) null))
              return;
            this.sphere.obj.GetComponent<MeshRenderer>().material = material;
          }));
        else
          LogManager.LogError("找不到material");
      }
      Timing.KillCoroutines(this.killHandle);
      this.killHandle = Timing.CallDelayed(0.04f, (Action) (() =>
      {
        Singleton<DrawSystemPool>.instance.HideDrawMesh(MeshType.Sphere, this.sphere);
        this.sphere = (DrawSystemMesh) null;
      }));
    }

    public void OnExit(AimIndicatorLineComponent com)
    {
      Singleton<DrawSystemPool>.instance.HideDrawMesh(MeshType.Sphere, this.sphere);
      this.sphere = (DrawSystemMesh) null;
    }
  }

  public class AimIndicatorCube : 
    AimIndicatorLineComponent.IAimIndicatorAreaBase,
    AimIndicatorLineComponent.IAimIndicatorBase,
    IDynamicReference,
    IDynamicCopy<AimIndicatorLineComponent.IAimIndicatorBase>,
    IReference
  {
    public SharedPVector3 mStart;
    public EntityGroupStartRotationType directionType;
    public SharedPVector3 mDirection;
    public SharedPVector3 mScale;
    public SharedPInt materialID;
    private DrawSystemMesh cube;
    private CoroutineHandle killHandle;

    public void SafeSetReferenceID(int uid)
    {
      this.mStart?.SafeSetReferenceID(uid);
      this.mDirection?.SafeSetReferenceID(uid);
      this.mScale?.SafeSetReferenceID(uid);
      this.materialID?.SafeSetReferenceID(uid);
    }

    public AimIndicatorLineComponent.IAimIndicatorBase Copy()
    {
      AimIndicatorLineComponent.AimIndicatorCube aimIndicatorCube = ReferencePool.Acquire<AimIndicatorLineComponent.AimIndicatorCube>();
      aimIndicatorCube.mStart = this.mStart?.Copy();
      aimIndicatorCube.directionType = this.directionType;
      aimIndicatorCube.mDirection = this.mDirection?.Copy();
      aimIndicatorCube.mScale = this.mScale?.Copy();
      aimIndicatorCube.materialID = this.materialID?.Copy();
      return (AimIndicatorLineComponent.IAimIndicatorBase) aimIndicatorCube;
    }

    public void Clear()
    {
      SharedPVector3 mStart = this.mStart;
      if (mStart != null)
        ((IReference) mStart).Release();
      SharedPVector3 mDirection = this.mDirection;
      if (mDirection != null)
        ((IReference) mDirection).Release();
      SharedPVector3 mScale = this.mScale;
      if (mScale != null)
        ((IReference) mScale).Release();
      SharedPInt materialId = this.materialID;
      if (materialId == null)
        return;
      ((IReference) materialId).Release();
    }

    public void OnEnter(AimIndicatorLineComponent com)
    {
      if (this.mStart == null || this.mScale == null)
        return;
      Vector3 position = this.mStart.GetValue();
      Quaternion centerRotation = this.GetCenterRotation(com);
      if (this.cube != null)
      {
        this.cube.obj.transform.SetPositionAndRotation(position, centerRotation);
      }
      else
      {
        Vector3 scale = this.mScale.Value;
        this.cube = DrawInGame.DrawCube(position, centerRotation, scale, DrawType.Outline, Color.gray);
        string path = "";
        SharedPInt materialId = this.materialID;
        if (ResourceSheetMananger.GetPath(materialId != null ? materialId.GetValue() : 61230590, ref path))
          ResourceManager.LoadAsset<Material>(AssetPathUtility.GetMaterialAsset(path), (CallBack<Material>) (material =>
          {
            if (!((UnityEngine.Object) this.cube?.obj != (UnityEngine.Object) null))
              return;
            this.cube.obj.GetComponent<MeshRenderer>().material = material;
          }));
        else
          LogManager.LogError("找不到material");
      }
      Timing.KillCoroutines(this.killHandle);
      this.killHandle = Timing.CallDelayed(0.04f, (Action) (() =>
      {
        Singleton<DrawSystemPool>.instance.HideDrawMesh(MeshType.Cube, this.cube);
        this.cube = (DrawSystemMesh) null;
      }));
    }

    public void OnExit(AimIndicatorLineComponent com)
    {
      Singleton<DrawSystemPool>.instance.HideDrawMesh(MeshType.Cube, this.cube);
      this.cube = (DrawSystemMesh) null;
    }

    private Quaternion GetCenterRotation(AimIndicatorLineComponent com)
    {
      BeObject mCasterObj = com.m_CasterObj;
      EntityGroupStartRotationType directionType = this.directionType;
      Vector3 one = Vector3.one;
      Quaternion centerRotation = Quaternion.identity;
      switch (directionType)
      {
        case EntityGroupStartRotationType.玩家准星朝向:
          LayerMask layerMask = (LayerMask) ~(1 << LayerManager.IgnoreRaycast | 1 << LayerManager.TransparentFX | 1 << LayerManager.UI | 1 << LayerManager.Overlay | 1 << LayerManager.Character);
          Vector3 position = mCasterObj.transform.position;
          centerRotation = Quaternion.LookRotation(Utility.CrossDirection());
          Vector3 end = centerRotation * Vector3.forward * 50f;
          Color red = Color.red;
          Debug.DrawLine(position, end, red, 5f, false);
          break;
        case EntityGroupStartRotationType.施法者当前身体朝向:
          if ((UnityEngine.Object) mCasterObj != (UnityEngine.Object) null)
          {
            centerRotation = Quaternion.Euler(mCasterObj.transform.localEulerAngles);
            break;
          }
          break;
        case EntityGroupStartRotationType.投射物自身方向:
          EntityUnit unit = Singleton<EntityManager>.GetInstance().GetUnit(com.UID);
          if (unit != null)
          {
            centerRotation = Quaternion.Euler(unit.beObject.transform.localEulerAngles);
            break;
          }
          break;
        case EntityGroupStartRotationType.施法者朝攻击目标方向:
          BeUnit attackTarget = mCasterObj.GetAttackTarget();
          centerRotation = attackTarget == null || attackTarget.Invalid() ? Quaternion.Euler(mCasterObj.transform.localEulerAngles) : Quaternion.LookRotation(attackTarget.beObject.transform.position - mCasterObj.transform.position);
          break;
        case EntityGroupStartRotationType.固定朝上:
          centerRotation = Quaternion.LookRotation(Vector3.up);
          break;
        case EntityGroupStartRotationType.自定义World方向:
          if (this.mDirection != null)
          {
            centerRotation = Quaternion.LookRotation(this.mDirection.Value);
            break;
          }
          break;
        case EntityGroupStartRotationType.固定零:
          centerRotation = Quaternion.LookRotation(new Vector3(0.0f, 0.0f, 0.0001f));
          break;
        case EntityGroupStartRotationType.自定义旋转:
          if (this.mDirection != null)
          {
            centerRotation = Quaternion.Euler(this.mDirection.Value);
            break;
          }
          break;
      }
      return centerRotation;
    }
  }

  public class AimIndicatorCylinder : 
    AimIndicatorLineComponent.IAimIndicatorAreaBase,
    AimIndicatorLineComponent.IAimIndicatorBase,
    IDynamicReference,
    IDynamicCopy<AimIndicatorLineComponent.IAimIndicatorBase>,
    IReference
  {
    public SharedPVector3 mStart;
    public EntityGroupStartRotationType directionType;
    public SharedPVector3 mDirection;
    public SharedPFloat mDiameter;
    public SharedPFloat mHeight;
    public SharedPInt materialID;
    private DrawSystemMesh cylinder;
    private CoroutineHandle killHandle;

    public void SafeSetReferenceID(int uid)
    {
      this.mStart?.SafeSetReferenceID(uid);
      this.mDirection?.SafeSetReferenceID(uid);
      this.mDiameter?.SafeSetReferenceID(uid);
      this.mHeight?.SafeSetReferenceID(uid);
      this.materialID?.SafeSetReferenceID(uid);
    }

    public AimIndicatorLineComponent.IAimIndicatorBase Copy()
    {
      AimIndicatorLineComponent.AimIndicatorCylinder indicatorCylinder = ReferencePool.Acquire<AimIndicatorLineComponent.AimIndicatorCylinder>();
      indicatorCylinder.mStart = this.mStart?.Copy();
      indicatorCylinder.directionType = this.directionType;
      indicatorCylinder.mDirection = this.mDirection?.Copy();
      indicatorCylinder.mDiameter = this.mDiameter?.Copy();
      indicatorCylinder.mHeight = this.mHeight?.Copy();
      indicatorCylinder.materialID = this.materialID?.Copy();
      return (AimIndicatorLineComponent.IAimIndicatorBase) indicatorCylinder;
    }

    public void Clear()
    {
      SharedPVector3 mStart = this.mStart;
      if (mStart != null)
        ((IReference) mStart).Release();
      SharedPVector3 mDirection = this.mDirection;
      if (mDirection != null)
        ((IReference) mDirection).Release();
      SharedPFloat mDiameter = this.mDiameter;
      if (mDiameter != null)
        ((IReference) mDiameter).Release();
      SharedPFloat mHeight = this.mHeight;
      if (mHeight != null)
        ((IReference) mHeight).Release();
      SharedPInt materialId = this.materialID;
      if (materialId == null)
        return;
      ((IReference) materialId).Release();
    }

    public void OnEnter(AimIndicatorLineComponent com)
    {
      if (this.mStart == null || this.mDiameter == null || this.mHeight == null)
        return;
      Vector3 position = this.mStart.GetValue();
      Quaternion centerRotation = this.GetCenterRotation(com);
      if (this.cylinder != null)
      {
        this.cylinder.obj.transform.SetPositionAndRotation(position, centerRotation);
      }
      else
      {
        float radius = this.mDiameter.GetValue() / 2f;
        float height = this.mHeight.GetValue();
        this.cylinder = DrawInGame.DrawCylinder(position, centerRotation, Vector3.one, radius, height, DrawType.Outline, Color.gray);
        string path = "";
        SharedPInt materialId = this.materialID;
        if (ResourceSheetMananger.GetPath(materialId != null ? materialId.GetValue() : 61230590, ref path))
          ResourceManager.LoadAsset<Material>(AssetPathUtility.GetMaterialAsset(path), (CallBack<Material>) (material =>
          {
            if (!((UnityEngine.Object) this.cylinder?.obj != (UnityEngine.Object) null))
              return;
            this.cylinder.obj.GetComponent<MeshRenderer>().material = material;
          }));
        else
          LogManager.LogError("找不到material");
      }
      Timing.KillCoroutines(this.killHandle);
      this.killHandle = Timing.CallDelayed(0.04f, (Action) (() =>
      {
        Singleton<DrawSystemPool>.instance.HideDrawMesh(MeshType.Cylinder, this.cylinder);
        this.cylinder = (DrawSystemMesh) null;
      }));
    }

    public void OnExit(AimIndicatorLineComponent com)
    {
      Singleton<DrawSystemPool>.instance.HideDrawMesh(MeshType.Cylinder, this.cylinder);
      this.cylinder = (DrawSystemMesh) null;
    }

    private Quaternion GetCenterRotation(AimIndicatorLineComponent com)
    {
      BeObject mCasterObj = com.m_CasterObj;
      EntityGroupStartRotationType directionType = this.directionType;
      Vector3 one = Vector3.one;
      Quaternion centerRotation = Quaternion.identity;
      switch (directionType)
      {
        case EntityGroupStartRotationType.玩家准星朝向:
          LayerMask layerMask = (LayerMask) ~(1 << LayerManager.IgnoreRaycast | 1 << LayerManager.TransparentFX | 1 << LayerManager.UI | 1 << LayerManager.Overlay | 1 << LayerManager.Character);
          Vector3 position = mCasterObj.transform.position;
          centerRotation = Quaternion.LookRotation(Utility.CrossDirection());
          Vector3 end = centerRotation * Vector3.forward * 50f;
          Color red = Color.red;
          Debug.DrawLine(position, end, red, 5f, false);
          break;
        case EntityGroupStartRotationType.施法者当前身体朝向:
          if ((UnityEngine.Object) mCasterObj != (UnityEngine.Object) null)
          {
            centerRotation = Quaternion.Euler(mCasterObj.transform.localEulerAngles);
            break;
          }
          break;
        case EntityGroupStartRotationType.投射物自身方向:
          EntityUnit unit = Singleton<EntityManager>.GetInstance().GetUnit(com.UID);
          if (unit != null)
          {
            centerRotation = Quaternion.Euler(unit.beObject.transform.localEulerAngles);
            break;
          }
          break;
        case EntityGroupStartRotationType.施法者朝攻击目标方向:
          BeUnit attackTarget = mCasterObj.GetAttackTarget();
          centerRotation = attackTarget == null || attackTarget.Invalid() ? Quaternion.Euler(mCasterObj.transform.localEulerAngles) : Quaternion.LookRotation(attackTarget.beObject.transform.position - mCasterObj.transform.position);
          break;
        case EntityGroupStartRotationType.固定朝上:
          centerRotation = Quaternion.LookRotation(Vector3.up);
          break;
        case EntityGroupStartRotationType.自定义World方向:
          if (this.mDirection != null)
          {
            centerRotation = Quaternion.LookRotation(this.mDirection.Value);
            break;
          }
          break;
        case EntityGroupStartRotationType.固定零:
          centerRotation = Quaternion.LookRotation(new Vector3(0.0f, 0.0f, 0.0001f));
          break;
        case EntityGroupStartRotationType.自定义旋转:
          if (this.mDirection != null)
          {
            centerRotation = Quaternion.Euler(this.mDirection.Value);
            break;
          }
          break;
      }
      return centerRotation;
    }
  }

  public class AimIndicatorSemicircle : 
    AimIndicatorLineComponent.IAimIndicatorAreaBase,
    AimIndicatorLineComponent.IAimIndicatorBase,
    IDynamicReference,
    IDynamicCopy<AimIndicatorLineComponent.IAimIndicatorBase>,
    IReference
  {
    public SharedPVector3 mStart;
    public EntityGroupStartRotationType directionType;
    public SharedPVector3 mDirection;
    public SharedPFloat mAngle;
    public SharedPFloat mRadius;
    public SharedPFloat mHeight;
    public SharedPInt materialID;
    private DrawSystemMesh semicircle;
    private CoroutineHandle killHandle;

    public void SafeSetReferenceID(int uid)
    {
      this.mStart?.SafeSetReferenceID(uid);
      this.mDirection?.SafeSetReferenceID(uid);
      this.mAngle?.SafeSetReferenceID(uid);
      this.mRadius?.SafeSetReferenceID(uid);
      this.mHeight?.SafeSetReferenceID(uid);
      this.materialID?.SafeSetReferenceID(uid);
    }

    public AimIndicatorLineComponent.IAimIndicatorBase Copy()
    {
      AimIndicatorLineComponent.AimIndicatorSemicircle indicatorSemicircle = ReferencePool.Acquire<AimIndicatorLineComponent.AimIndicatorSemicircle>();
      indicatorSemicircle.mStart = this.mStart?.Copy();
      indicatorSemicircle.directionType = this.directionType;
      indicatorSemicircle.mDirection = this.mDirection?.Copy();
      indicatorSemicircle.mAngle = this.mAngle?.Copy();
      indicatorSemicircle.mRadius = this.mRadius?.Copy();
      indicatorSemicircle.mHeight = this.mHeight?.Copy();
      indicatorSemicircle.materialID = this.materialID?.Copy();
      return (AimIndicatorLineComponent.IAimIndicatorBase) indicatorSemicircle;
    }

    public void Clear()
    {
      SharedPVector3 mStart = this.mStart;
      if (mStart != null)
        ((IReference) mStart).Release();
      SharedPVector3 mDirection = this.mDirection;
      if (mDirection != null)
        ((IReference) mDirection).Release();
      SharedPFloat mAngle = this.mAngle;
      if (mAngle != null)
        ((IReference) mAngle).Release();
      SharedPFloat mRadius = this.mRadius;
      if (mRadius != null)
        ((IReference) mRadius).Release();
      SharedPFloat mHeight = this.mHeight;
      if (mHeight != null)
        ((IReference) mHeight).Release();
      SharedPInt materialId = this.materialID;
      if (materialId == null)
        return;
      ((IReference) materialId).Release();
    }

    public void OnEnter(AimIndicatorLineComponent com)
    {
      if (this.mStart == null || this.mAngle == null || this.mRadius == null || this.mHeight == null)
        return;
      Vector3 position = this.mStart.GetValue();
      Quaternion centerRotation = this.GetCenterRotation(com);
      if (this.semicircle != null)
      {
        this.semicircle.obj.transform.SetPositionAndRotation(position, centerRotation);
      }
      else
      {
        float angle = this.mAngle.GetValue();
        float radius = this.mRadius.GetValue();
        float height = this.mHeight.GetValue();
        this.semicircle = DrawInGame.DrawSemicircle(position, centerRotation, Vector3.one, angle, radius, height, DrawType.Outline, Color.gray);
        string path = "";
        SharedPInt materialId = this.materialID;
        if (ResourceSheetMananger.GetPath(materialId != null ? materialId.GetValue() : 61230590, ref path))
          ResourceManager.LoadAsset<Material>(AssetPathUtility.GetMaterialAsset(path), (CallBack<Material>) (material =>
          {
            if (!((UnityEngine.Object) this.semicircle?.obj != (UnityEngine.Object) null))
              return;
            this.semicircle.obj.GetComponent<MeshRenderer>().material = material;
          }));
        else
          LogManager.LogError("找不到material");
      }
      Timing.KillCoroutines(this.killHandle);
      this.killHandle = Timing.CallDelayed(0.04f, (Action) (() =>
      {
        Singleton<DrawSystemPool>.instance.HideDrawMesh(MeshType.Semicircle, this.semicircle);
        this.semicircle = (DrawSystemMesh) null;
      }));
    }

    public void OnExit(AimIndicatorLineComponent com)
    {
      Singleton<DrawSystemPool>.instance.HideDrawMesh(MeshType.Semicircle, this.semicircle);
      this.semicircle = (DrawSystemMesh) null;
    }

    private Quaternion GetCenterRotation(AimIndicatorLineComponent com)
    {
      BeObject mCasterObj = com.m_CasterObj;
      EntityGroupStartRotationType directionType = this.directionType;
      Vector3 one = Vector3.one;
      Quaternion centerRotation = Quaternion.identity;
      switch (directionType)
      {
        case EntityGroupStartRotationType.玩家准星朝向:
          LayerMask layerMask = (LayerMask) ~(1 << LayerManager.IgnoreRaycast | 1 << LayerManager.TransparentFX | 1 << LayerManager.UI | 1 << LayerManager.Overlay | 1 << LayerManager.Character);
          Vector3 position = mCasterObj.transform.position;
          centerRotation = Quaternion.LookRotation(Utility.CrossDirection());
          Vector3 end = centerRotation * Vector3.forward * 50f;
          Color red = Color.red;
          Debug.DrawLine(position, end, red, 5f, false);
          break;
        case EntityGroupStartRotationType.施法者当前身体朝向:
          if ((UnityEngine.Object) mCasterObj != (UnityEngine.Object) null)
          {
            centerRotation = Quaternion.Euler(mCasterObj.transform.localEulerAngles);
            break;
          }
          break;
        case EntityGroupStartRotationType.投射物自身方向:
          EntityUnit unit = Singleton<EntityManager>.GetInstance().GetUnit(com.UID);
          if (unit != null)
          {
            centerRotation = Quaternion.Euler(unit.beObject.transform.localEulerAngles);
            break;
          }
          break;
        case EntityGroupStartRotationType.施法者朝攻击目标方向:
          BeUnit attackTarget = mCasterObj.GetAttackTarget();
          centerRotation = attackTarget == null || attackTarget.Invalid() ? Quaternion.Euler(mCasterObj.transform.localEulerAngles) : Quaternion.LookRotation(attackTarget.beObject.transform.position - mCasterObj.transform.position);
          break;
        case EntityGroupStartRotationType.固定朝上:
          centerRotation = Quaternion.LookRotation(Vector3.up);
          break;
        case EntityGroupStartRotationType.自定义World方向:
          if (this.mDirection != null)
          {
            centerRotation = Quaternion.LookRotation(this.mDirection.Value);
            break;
          }
          break;
        case EntityGroupStartRotationType.固定零:
          centerRotation = Quaternion.LookRotation(new Vector3(0.0f, 0.0f, 0.0001f));
          break;
        case EntityGroupStartRotationType.自定义旋转:
          if (this.mDirection != null)
          {
            centerRotation = Quaternion.Euler(this.mDirection.Value);
            break;
          }
          break;
      }
      return centerRotation;
    }
  }

  public class AimIndicatorEffect : 
    AimIndicatorLineComponent.IAimIndicatorAreaBase,
    AimIndicatorLineComponent.IAimIndicatorBase,
    IDynamicReference,
    IDynamicCopy<AimIndicatorLineComponent.IAimIndicatorBase>,
    IReference
  {
    public SharedPVector3 mStart;
    public EntityGroupStartRotationType directionType;
    public SharedPVector3 mDirection;
    public SharedPVector3 mScale;
    public SharedPInt effectID;
    private EffectData effectData;
    private CoroutineHandle killHandle;
    private Vector3 pos;
    private Quaternion rot;
    private Vector3 scale;

    public void SafeSetReferenceID(int uid)
    {
      this.mStart?.SafeSetReferenceID(uid);
      this.mScale?.SafeSetReferenceID(uid);
      this.mDirection?.SafeSetReferenceID(uid);
      this.effectID?.SafeSetReferenceID(uid);
    }

    public AimIndicatorLineComponent.IAimIndicatorBase Copy()
    {
      AimIndicatorLineComponent.AimIndicatorEffect aimIndicatorEffect = ReferencePool.Acquire<AimIndicatorLineComponent.AimIndicatorEffect>();
      aimIndicatorEffect.mStart = this.mStart?.Copy();
      aimIndicatorEffect.mScale = this.mScale?.Copy();
      aimIndicatorEffect.directionType = this.directionType;
      aimIndicatorEffect.mDirection = this.mDirection?.Copy();
      aimIndicatorEffect.effectID = this.effectID?.Copy();
      return (AimIndicatorLineComponent.IAimIndicatorBase) aimIndicatorEffect;
    }

    public void Clear()
    {
      SharedPVector3 mStart = this.mStart;
      if (mStart != null)
        ((IReference) mStart).Release();
      SharedPVector3 mScale = this.mScale;
      if (mScale != null)
        ((IReference) mScale).Release();
      SharedPVector3 mDirection = this.mDirection;
      if (mDirection != null)
        ((IReference) mDirection).Release();
      SharedPInt effectId = this.effectID;
      if (effectId == null)
        return;
      ((IReference) effectId).Release();
    }

    public void OnEnter(AimIndicatorLineComponent com)
    {
      if (this.mStart == null || this.effectID == null)
        return;
      this.pos = this.mStart.GetValue();
      SharedPVector3 mScale = this.mScale;
      this.scale = mScale != null ? mScale.GetValue() : Vector3.one;
      this.rot = this.GetCenterRotation(com);
      if (this.effectData == null)
      {
        int num = this.effectID.GetValue();
        EffectCompose compose = new EffectCompose()
        {
          ExcelID = num,
          Position = this.pos,
          Rotation = this.rot,
          Scale = this.scale,
          Independent = true,
          ForceFollow = false,
          Parent = (GameObject) null,
          ForceFollowObject = (GameObject) null,
          PosOffset = Vector3.zero,
          DurationTime = -1f,
          OriginalCreator = com.m_Caster,
          FollowRotation = false
        };
        // ISSUE: method pointer
        this.effectData = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(this.\u003COnEnter\u003Eg__CallBack\u007C13_0));
      }
      else if ((bool) (UnityEngine.Object) this.effectData.BeObject)
      {
        Transform transform = this.effectData.BeObject.transform;
        transform.SetPositionAndRotation(this.pos, this.rot);
        transform.localScale = this.scale;
      }
      Timing.KillCoroutines(this.killHandle);
      this.killHandle = Timing.CallDelayed(0.04f, new Action(this.HideEffect));
    }

    [CompilerGenerated]
    private void \u003COnEnter\u003Eg__CallBack\u007C13_0(EffectObject effect)
    {
      if (!((UnityEngine.Object) effect))
        return;
      effect.transform.SetPositionAndRotation(this.pos, this.rot);
    }

    public void OnExit(AimIndicatorLineComponent com) => this.HideEffect();

    private void HideEffect()
    {
      this.effectData?.Recycle();
      this.effectData = (EffectData) null;
    }

    private Quaternion GetCenterRotation(AimIndicatorLineComponent com)
    {
      BeObject mCasterObj = com.m_CasterObj;
      EntityGroupStartRotationType directionType = this.directionType;
      Vector3 one = Vector3.one;
      Quaternion centerRotation = Quaternion.identity;
      switch (directionType)
      {
        case EntityGroupStartRotationType.玩家准星朝向:
          LayerMask layerMask = (LayerMask) ~(1 << LayerManager.IgnoreRaycast | 1 << LayerManager.TransparentFX | 1 << LayerManager.UI | 1 << LayerManager.Overlay | 1 << LayerManager.Character);
          Vector3 position = mCasterObj.transform.position;
          centerRotation = Quaternion.LookRotation(Utility.CrossDirection());
          Vector3 end = centerRotation * Vector3.forward * 50f;
          Color red = Color.red;
          Debug.DrawLine(position, end, red, 5f, false);
          break;
        case EntityGroupStartRotationType.施法者当前身体朝向:
          if ((UnityEngine.Object) mCasterObj != (UnityEngine.Object) null)
          {
            centerRotation = Quaternion.Euler(mCasterObj.transform.localEulerAngles);
            break;
          }
          break;
        case EntityGroupStartRotationType.投射物自身方向:
          EntityUnit unit = Singleton<EntityManager>.GetInstance().GetUnit(com.UID);
          if (unit != null)
          {
            centerRotation = Quaternion.Euler(unit.beObject.transform.localEulerAngles);
            break;
          }
          break;
        case EntityGroupStartRotationType.施法者朝攻击目标方向:
          BeUnit attackTarget = mCasterObj.GetAttackTarget();
          centerRotation = attackTarget == null || attackTarget.Invalid() ? Quaternion.Euler(mCasterObj.transform.localEulerAngles) : Quaternion.LookRotation(attackTarget.beObject.transform.position - mCasterObj.transform.position);
          break;
        case EntityGroupStartRotationType.固定朝上:
          centerRotation = Quaternion.LookRotation(Vector3.up);
          break;
        case EntityGroupStartRotationType.自定义World方向:
          if (this.mDirection != null)
          {
            centerRotation = Quaternion.LookRotation(this.mDirection.Value);
            break;
          }
          break;
        case EntityGroupStartRotationType.固定零:
          centerRotation = Quaternion.LookRotation(new Vector3(0.0f, 0.0f, 0.0001f));
          break;
        case EntityGroupStartRotationType.自定义旋转:
          if (this.mDirection != null)
          {
            centerRotation = Quaternion.Euler(this.mDirection.Value);
            break;
          }
          break;
      }
      return centerRotation;
    }
  }

  public class AimIndicatorDecal : 
    AimIndicatorLineComponent.IAimIndicatorAreaBase,
    AimIndicatorLineComponent.IAimIndicatorBase,
    IDynamicReference,
    IDynamicCopy<AimIndicatorLineComponent.IAimIndicatorBase>,
    IReference
  {
    public SharedPVector3 mStart;
    public EntityGroupStartRotationType directionType;
    public SharedPVector3 mDirection;
    public SharedPVector3 mScale;
    public SharedPInt effectID;
    private SurfaceEntityData decalData;
    private CoroutineHandle killHandle;

    public void SafeSetReferenceID(int uid)
    {
      this.mStart?.SafeSetReferenceID(uid);
      this.mScale?.SafeSetReferenceID(uid);
      this.mDirection?.SafeSetReferenceID(uid);
      this.effectID?.SafeSetReferenceID(uid);
    }

    public AimIndicatorLineComponent.IAimIndicatorBase Copy()
    {
      AimIndicatorLineComponent.AimIndicatorDecal aimIndicatorDecal = ReferencePool.Acquire<AimIndicatorLineComponent.AimIndicatorDecal>();
      aimIndicatorDecal.mStart = this.mStart?.Copy();
      aimIndicatorDecal.mScale = this.mScale?.Copy();
      aimIndicatorDecal.directionType = this.directionType;
      aimIndicatorDecal.mDirection = this.mDirection?.Copy();
      aimIndicatorDecal.effectID = this.effectID?.Copy();
      return (AimIndicatorLineComponent.IAimIndicatorBase) aimIndicatorDecal;
    }

    public void Clear()
    {
      SharedPVector3 mStart = this.mStart;
      if (mStart != null)
        ((IReference) mStart).Release();
      SharedPVector3 mScale = this.mScale;
      if (mScale != null)
        ((IReference) mScale).Release();
      SharedPVector3 mDirection = this.mDirection;
      if (mDirection != null)
        ((IReference) mDirection).Release();
      SharedPInt effectId = this.effectID;
      if (effectId == null)
        return;
      ((IReference) effectId).Release();
    }

    public void OnEnter(AimIndicatorLineComponent com)
    {
      if (this.mStart == null || this.effectID == null)
        return;
      Vector3 position = this.mStart.GetValue();
      Quaternion centerRotation = this.GetCenterRotation(com);
      if (this.decalData == null)
      {
        SharedPVector3 mScale = this.mScale;
        Vector3 scale = mScale != null ? mScale.GetValue() : Vector3.one;
        this.decalData = Singleton<SurfaceManager>.instance.SpawnDecal(this.effectID.GetValue(), position, centerRotation, scale, false, 10f, 0.1f);
      }
      SurfaceObject beObject = this.decalData?.BeObject;
      if ((bool) (UnityEngine.Object) beObject)
        beObject.transform.SetPositionAndRotation(position, centerRotation);
      Timing.KillCoroutines(this.killHandle);
      this.killHandle = Timing.CallDelayed(0.04f, new Action(this.UnSpawnDecal));
    }

    public void OnExit(AimIndicatorLineComponent com)
    {
      this.UnSpawnDecal();
      Timing.KillCoroutines(this.killHandle);
    }

    private void UnSpawnDecal()
    {
      if (this.decalData != null)
        Singleton<SurfaceManager>.instance.UnSpawnDecal(this.decalData);
      this.decalData = (SurfaceEntityData) null;
    }

    private Quaternion GetCenterRotation(AimIndicatorLineComponent com)
    {
      BeObject mCasterObj = com.m_CasterObj;
      EntityGroupStartRotationType directionType = this.directionType;
      Vector3 one = Vector3.one;
      Quaternion centerRotation = Quaternion.identity;
      switch (directionType)
      {
        case EntityGroupStartRotationType.玩家准星朝向:
          LayerMask layerMask = (LayerMask) ~(1 << LayerManager.IgnoreRaycast | 1 << LayerManager.TransparentFX | 1 << LayerManager.UI | 1 << LayerManager.Overlay | 1 << LayerManager.Character);
          Vector3 position = mCasterObj.transform.position;
          centerRotation = Quaternion.LookRotation(Utility.CrossDirection());
          Vector3 end = centerRotation * Vector3.forward * 50f;
          Color red = Color.red;
          Debug.DrawLine(position, end, red, 5f, false);
          break;
        case EntityGroupStartRotationType.施法者当前身体朝向:
          if ((UnityEngine.Object) mCasterObj != (UnityEngine.Object) null)
          {
            centerRotation = Quaternion.Euler(mCasterObj.transform.localEulerAngles);
            break;
          }
          break;
        case EntityGroupStartRotationType.投射物自身方向:
          EntityUnit unit = Singleton<EntityManager>.GetInstance().GetUnit(com.UID);
          if (unit != null)
          {
            centerRotation = Quaternion.Euler(unit.beObject.transform.localEulerAngles);
            break;
          }
          break;
        case EntityGroupStartRotationType.施法者朝攻击目标方向:
          BeUnit attackTarget = mCasterObj.GetAttackTarget();
          centerRotation = attackTarget == null || attackTarget.Invalid() ? Quaternion.Euler(mCasterObj.transform.localEulerAngles) : Quaternion.LookRotation(attackTarget.beObject.transform.position - mCasterObj.transform.position);
          break;
        case EntityGroupStartRotationType.固定朝上:
          centerRotation = Quaternion.LookRotation(Vector3.up);
          break;
        case EntityGroupStartRotationType.自定义World方向:
          if (this.mDirection != null)
          {
            centerRotation = Quaternion.LookRotation(this.mDirection.Value);
            break;
          }
          break;
        case EntityGroupStartRotationType.固定零:
          centerRotation = Quaternion.LookRotation(new Vector3(0.0f, 0.0f, 0.0001f));
          break;
        case EntityGroupStartRotationType.自定义旋转:
          if (this.mDirection != null)
          {
            centerRotation = Quaternion.Euler(this.mDirection.Value);
            break;
          }
          break;
      }
      return centerRotation;
    }
  }
}
