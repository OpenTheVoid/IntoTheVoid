// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityAssignTargetFunc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public abstract class EntityAssignTargetFunc : 
  IEntityGetTarget,
  IDynamicParams<IEntityGetTarget>,
  IDynamicReference,
  IDynamicCopy<IEntityGetTarget>,
  IReference,
  IDynamicEditorInit
{
  protected int _excelID;
  protected BeUnit _owner;
  protected BeUnit _caster;

  public virtual void SafeSetReferenceID(int uid)
  {
  }

  public abstract IEntityGetTarget Copy();

  public virtual void Clear()
  {
  }

  public void Init(int excelID, BeUnit owner, BeUnit caster)
  {
    this._excelID = excelID;
    this._owner = owner;
    this._caster = caster;
  }

  public abstract BeUnit[] GetTarget(List<BeUnit> inputTarget, int count);

  protected bool NoTargetList(CommonNewEntityGroupComponent com)
  {
    return com.targets == null || com.targets.Value == null || com.targets.Value.Count == 0;
  }

  public void EditorInit()
  {
  }
}
