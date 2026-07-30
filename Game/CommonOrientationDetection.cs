// Decompiled with JetBrains decompiler
// Type: CommonOrientationDetection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonOrientationDetection : CommonComponentBase
{
  public CommonOrientationDetection.IUnit objA;
  public CommonOrientationDetection.IUnit objB;
  public SharedPFloat angle;
  public SharedPBool isForward;
  public SharedPBool isBack;
  public SharedPBool isLeft;
  public SharedPBool isRight;

  public override void EditorInit()
  {
    this.angle = SharedPFloat.Acquire();
    this.isForward = SharedPBool.Acquire();
    this.isBack = SharedPBool.Acquire();
    this.isLeft = SharedPBool.Acquire();
    this.isRight = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.objA?.SafeSetReferenceID(uid);
    this.objB?.SafeSetReferenceID(uid);
    this.angle?.SafeSetReferenceID(uid);
    this.isForward?.SafeSetReferenceID(uid);
    this.isBack?.SafeSetReferenceID(uid);
    this.isLeft?.SafeSetReferenceID(uid);
    this.isRight?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonOrientationDetection orientationDetection = ReferencePool.Acquire<CommonOrientationDetection>();
    orientationDetection.objA = this.objA?.Copy();
    orientationDetection.objB = this.objB?.Copy();
    orientationDetection.angle = this.angle?.Copy();
    orientationDetection.isForward = this.isForward?.Copy();
    orientationDetection.isBack = this.isBack?.Copy();
    orientationDetection.isLeft = this.isLeft?.Copy();
    orientationDetection.isRight = this.isRight?.Copy();
    return (IComponent) orientationDetection;
  }

  public override void Clear()
  {
    CommonOrientationDetection.IUnit objA = this.objA;
    if (objA != null)
      ((IReference) objA).Release();
    CommonOrientationDetection.IUnit objB = this.objB;
    if (objB != null)
      ((IReference) objB).Release();
    SharedPFloat angle = this.angle;
    if (angle != null)
      ((IReference) angle).Release();
    SharedPBool isForward = this.isForward;
    if (isForward != null)
      ((IReference) isForward).Release();
    SharedPBool isBack = this.isBack;
    if (isBack != null)
      ((IReference) isBack).Release();
    SharedPBool isLeft = this.isLeft;
    if (isLeft != null)
      ((IReference) isLeft).Release();
    SharedPBool isRight = this.isRight;
    if (isRight == null)
      return;
    ((IReference) isRight).Release();
  }

  public override bool OnEnter()
  {
    GameObject gameObject1 = this.objA?.GetGameObject() ?? (GameObject) null;
    if ((Object) gameObject1 == (Object) null)
      return false;
    GameObject gameObject2 = this.objB?.GetGameObject() ?? (GameObject) null;
    if ((Object) gameObject2 == (Object) null)
      return false;
    Transform transform = gameObject1.transform;
    Vector3 to = Vector3.ProjectOnPlane(gameObject2.transform.position - transform.position, transform.up);
    float num = Vector3.SignedAngle(transform.forward, to, transform.up);
    if ((double) num < 0.0)
      num += 360f;
    this.angle?.SetValue(num);
    if ((double) num >= 90.0 && (double) num < 270.0)
    {
      this.isForward?.SetValue(false);
      this.isBack?.SetValue(true);
    }
    else
    {
      this.isForward?.SetValue(true);
      this.isBack?.SetValue(false);
    }
    if ((double) num >= 0.0 && (double) num < 180.0)
    {
      this.isLeft?.SetValue(false);
      this.isRight?.SetValue(true);
    }
    else
    {
      this.isLeft?.SetValue(true);
      this.isRight?.SetValue(false);
    }
    return true;
  }

  public override bool OnExit() => true;

  public interface IUnit : 
    IDynamicParams<CommonOrientationDetection.IUnit>,
    IDynamicReference,
    IDynamicCopy<CommonOrientationDetection.IUnit>,
    IReference,
    IDynamicEditorInit
  {
    GameObject GetGameObject();
  }

  public class DynamicBeUnit : 
    CommonOrientationDetection.IUnit,
    IDynamicParams<CommonOrientationDetection.IUnit>,
    IDynamicReference,
    IDynamicCopy<CommonOrientationDetection.IUnit>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPBeUnit inputBeUnit;

    public void SafeSetReferenceID(int uid) => this.inputBeUnit?.SafeSetReferenceID(uid);

    public CommonOrientationDetection.IUnit Copy()
    {
      CommonOrientationDetection.DynamicBeUnit dynamicBeUnit = ReferencePool.Acquire<CommonOrientationDetection.DynamicBeUnit>();
      dynamicBeUnit.inputBeUnit = this.inputBeUnit?.Copy();
      return (CommonOrientationDetection.IUnit) dynamicBeUnit;
    }

    public void Clear()
    {
      SharedPBeUnit inputBeUnit = this.inputBeUnit;
      if (inputBeUnit == null)
        return;
      ((IReference) inputBeUnit).Release();
    }

    public GameObject GetGameObject()
    {
      return this.inputBeUnit == null || this.inputBeUnit.Value == null || (Object) this.inputBeUnit.Value.beObject == (Object) null ? (GameObject) null : this.inputBeUnit.Value.beObject.gameObject;
    }

    public void EditorInit()
    {
    }
  }

  public class CameraGameObject : 
    CommonOrientationDetection.IUnit,
    IDynamicParams<CommonOrientationDetection.IUnit>,
    IDynamicReference,
    IDynamicCopy<CommonOrientationDetection.IUnit>,
    IReference,
    IDynamicEditorInit
  {
    public void SafeSetReferenceID(int uid)
    {
    }

    public CommonOrientationDetection.IUnit Copy()
    {
      return (CommonOrientationDetection.IUnit) ReferencePool.Acquire<CommonOrientationDetection.CameraGameObject>();
    }

    public void Clear()
    {
    }

    public GameObject GetGameObject() => Singleton<CameraManager>.instance.MainCamera.gameObject;
    public void EditorInit()
    {
    }
  }
}
