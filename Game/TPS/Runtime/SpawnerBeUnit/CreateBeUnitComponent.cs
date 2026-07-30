// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SpawnerBeUnit.CreateBeUnitComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.SpawnerBeUnit;

public abstract class CreateBeUnitComponent : 
  ICreateBeUnit,
  IDynamicParams<ICreateBeUnit>,
  IDynamicReference,
  IDynamicCopy<ICreateBeUnit>,
  IReference,
  IDynamicEditorInit
{
  public abstract void SafeSetReferenceID(int uid);

  public abstract ICreateBeUnit Copy();

  public abstract void Clear();

  public abstract BeUnit Create(BeUnit caster);
  public void EditorInit()
  {
  }
}
