// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SpawnerBeUnit.CreateSingleBeUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.SpawnerBeUnit;

public abstract class CreateSingleBeUnit : 
  ICreateBeUnit,
  IDynamicParams<ICreateBeUnit>,
  IDynamicReference,
  IDynamicCopy<ICreateBeUnit>,
  IReference,
  IDynamicEditorInit
{
  public SharedPInt LevelShtID;
  public IBeUnitSpawnerPos StartPos;
  public IBeUnitSpawnerRot StartRot;
  public SharedPBeUnit Creator;

  public virtual void SafeSetReferenceID(int uid)
  {
    this.LevelShtID?.SafeSetReferenceID(uid);
    this.StartPos?.SafeSetReferenceID(uid);
    this.StartRot?.SafeSetReferenceID(uid);
    this.Creator?.SafeSetReferenceID(uid);
  }

  public abstract ICreateBeUnit Copy();

  protected virtual void CopySelf(CreateSingleBeUnit com)
  {
    com.LevelShtID = this.LevelShtID?.Copy();
    com.StartPos = this.StartPos?.Copy();
    com.StartRot = this.StartRot?.Copy();
    com.Creator = this.Creator?.Copy();
  }

  public virtual void Clear()
  {
    SharedPInt levelShtId = this.LevelShtID;
    if (levelShtId != null)
      ((IReference) levelShtId).Release();
    IBeUnitSpawnerPos startPos = this.StartPos;
    if (startPos != null)
      ((IReference) startPos).Release();
    IBeUnitSpawnerRot startRot = this.StartRot;
    if (startRot != null)
      ((IReference) startRot).Release();
    SharedPBeUnit creator = this.Creator;
    if (creator == null)
      return;
    ((IReference) creator).Release();
  }

  public abstract BeUnit Create(BeUnit caster);

  protected BeUnit GetCreator(BeUnit caster) => this.Creator?.GetValue() ?? caster;
  public void EditorInit()
  {
  }
}
