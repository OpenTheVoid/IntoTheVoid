// Decompiled with JetBrains decompiler
// Type: AverageIntPredict
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class AverageIntPredict : 
  IFitterInterface<SharedPInt[], SharedPInt>,
  IDynamicParams<IFitterInterface<SharedPInt[], SharedPInt>>,
  IDynamicReference,
  IDynamicCopy<IFitterInterface<SharedPInt[], SharedPInt>>,
  IReference,
  IDynamicEditorInit
{
  public void Fitter(SharedPInt[] input, ref SharedPInt output)
  {
    int average = PredictUtility.CalculateAverage(input);
    output?.SetValue(average);
  }

  public void SafeSetReferenceID(int uid)
  {
  }

  public IFitterInterface<SharedPInt[], SharedPInt> Copy()
  {
    return (IFitterInterface<SharedPInt[], SharedPInt>) ReferencePool.Acquire<AverageIntPredict>();
  }

  public void Clear()
  {
  }

  public void EditorInit()
  {
  }
}
