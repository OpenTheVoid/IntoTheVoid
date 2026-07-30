// Decompiled with JetBrains decompiler
// Type: IFitterInterface`2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public interface IFitterInterface<T1, T2> : 
  IDynamicParams<IFitterInterface<T1, T2>>,
  IDynamicReference,
  IDynamicCopy<IFitterInterface<T1, T2>>,
  IReference,
  IDynamicEditorInit
{
  void Fitter(T1 input, ref T2 output);
}
