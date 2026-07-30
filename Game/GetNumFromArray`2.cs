// Decompiled with JetBrains decompiler
// Type: GetNumFromArray`2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public abstract class GetNumFromArray<T1, T2> : 
  IGetNumFromArray,
  IDynamicParams<IGetNumFromArray>,
  IDynamicReference,
  IDynamicCopy<IGetNumFromArray>,
  IReference,
  IDynamicEditorInit
{
  public T1 input;
  public IFitterInterface<T1, T2> func;
  public T2 output;

  public void Invoke() => this.func?.Fitter(this.input, ref this.output);

  public abstract void SafeSetReferenceID(int uid);

  public abstract IGetNumFromArray Copy();

  public abstract void Clear();

  public void EditorInit()
  {
  }
}
