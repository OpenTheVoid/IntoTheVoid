// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityGetStartRotFunc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public abstract class EntityGetStartRotFunc : 
  IEntityGetStartRotation,
  IDynamicParams<IEntityGetStartRotation>,
  IDynamicReference,
  IDynamicCopy<IEntityGetStartRotation>,
  IReference,
  IDynamicEditorInit
{
  public static Vector3 ConstVector3Zero = new Vector3(0.0f, 0.0f, 0.0001f);
  protected int _excelID;
  protected BeUnit _owner;
  protected BeUnit _caster;

  public virtual void SafeSetReferenceID(int uid)
  {
  }

  public abstract IEntityGetStartRotation Copy();

  public virtual void Clear()
  {
  }

  public void Init(int excelID, BeUnit owner, BeUnit caster)
  {
    this._excelID = excelID;
    this._owner = owner;
    this._caster = caster;
  }

  public abstract Quaternion GetRot();

  public void EditorInit()
  {
  }
}
