// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TrackMoveBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public abstract class TrackMoveBase : 
  ITrackMoveInterface,
  IDynamicParams<ITrackMoveInterface>,
  IDynamicReference,
  IDynamicCopy<ITrackMoveInterface>,
  IReference,
  IDynamicEditorInit
{
  public ITarget[] SelectFirstTargetFunc;
  public SharedPBeUnit R_BeUnit;
  public SharedPFloat Weight;
  protected EntityUnit m_Entity;
  protected EntityObject m_EntityObj;
  protected int UID;

  public void Init(int uid, EntityUnit entityUnit)
  {
    this.UID = uid;
    this.m_Entity = entityUnit;
    this.m_EntityObj = entityUnit.beObject;
  }

  public abstract ITrackMoveInterface Copy();

  public virtual void SafeSetReferenceID(int uid)
  {
    ITarget[] selectFirstTargetFunc = this.SelectFirstTargetFunc;
    if (selectFirstTargetFunc != null)
      selectFirstTargetFunc.SafeSetReferenceID(uid);
    this.R_BeUnit?.SafeSetReferenceID(uid);
    this.Weight?.SafeSetReferenceID(uid);
  }

  public virtual void Clear()
  {
    ITarget[] selectFirstTargetFunc = this.SelectFirstTargetFunc;
    if (selectFirstTargetFunc != null)
      selectFirstTargetFunc.Release();
    SharedPBeUnit rBeUnit = this.R_BeUnit;
    if (rBeUnit != null)
      ((IReference) rBeUnit).Release();
    SharedPFloat weight = this.Weight;
    if (weight == null)
      return;
    ((IReference) weight).Release();
  }

  public abstract bool OnEnter();

  public abstract bool OnExit();

  public abstract bool IsMoveNext();

  protected void SelectTargetPos(ref BeUnit beUnit, ref Vector3 pos)
  {
    GameObject targetGameObject = (GameObject) null;
    for (int index = 0; index < this.SelectFirstTargetFunc.Length; ++index)
    {
      ITarget target = this.SelectFirstTargetFunc[index];
      if (target != null && target.GetTargetPos(ref beUnit, ref pos, ref targetGameObject))
        break;
    }
  }

  public void EditorInit()
  {
  }
}
