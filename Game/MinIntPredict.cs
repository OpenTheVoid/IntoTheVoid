// Decompiled with JetBrains decompiler
// Type: MinIntPredict
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class MinIntPredict : 
  IFitterInterface<SharedPInt[], SharedPInt>,
  IDynamicParams<IFitterInterface<SharedPInt[], SharedPInt>>,
  IDynamicReference,
  IDynamicCopy<IFitterInterface<SharedPInt[], SharedPInt>>,
  IReference,
  IDynamicEditorInit
{
  public void Fitter(SharedPInt[] input, ref SharedPInt output)
  {
    int minValue = PredictUtility.FindMinValue(input);
    output?.SetValue(minValue);
  }

  public void SafeSetReferenceID(int uid)
  {
  }

  public IFitterInterface<SharedPInt[], SharedPInt> Copy()
  {
    return (IFitterInterface<SharedPInt[], SharedPInt>) ReferencePool.Acquire<MinIntPredict>();
  }

  public void Clear()
  {
  }

  public void EditorInit()
  {
  }
}
