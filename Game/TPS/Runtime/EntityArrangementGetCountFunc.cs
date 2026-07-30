// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityArrangementGetCountFunc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime;

public abstract class EntityArrangementGetCountFunc : 
  IEntityGetCount,
  IDynamicParams<IEntityGetCount>,
  IDynamicReference,
  IDynamicCopy<IEntityGetCount>,
  IReference,
  IDynamicEditorInit
{
  protected int _excelID;
  protected BeUnit _owner;
  protected BeUnit _caster;

  public virtual void SafeSetReferenceID(int uid)
  {
  }

  public abstract IEntityGetCount Copy();

  public void Init(int excelID, BeUnit owner, BeUnit caster)
  {
    this._excelID = excelID;
    this._owner = owner;
    this._caster = caster;
  }

  public abstract int GetCount();

  public virtual void Clear()
  {
  }

  public void EditorInit()
  {
  }
}
