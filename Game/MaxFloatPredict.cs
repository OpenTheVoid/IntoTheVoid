// Decompiled with JetBrains decompiler
// Type: MaxFloatPredict
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class MaxFloatPredict : 
  IFitterInterface<SharedPFloat[], SharedPFloat>,
  IDynamicParams<IFitterInterface<SharedPFloat[], SharedPFloat>>,
  IDynamicReference,
  IDynamicCopy<IFitterInterface<SharedPFloat[], SharedPFloat>>,
  IReference,
  IDynamicEditorInit
{
  public void Fitter(SharedPFloat[] input, ref SharedPFloat output)
  {
    float maxValue = PredictUtility.FindMaxValue(input);
    output?.SetValue(maxValue);
  }

  public void SafeSetReferenceID(int uid)
  {
  }

  public IFitterInterface<SharedPFloat[], SharedPFloat> Copy()
  {
    return (IFitterInterface<SharedPFloat[], SharedPFloat>) ReferencePool.Acquire<MaxFloatPredict>();
  }

  public void Clear()
  {
  }

  public void EditorInit()
  {
  }
}
