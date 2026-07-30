// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.FloatUnityFormat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class FloatUnityFormat : 
  IFormat<float>,
  IDynamicReference,
  IDynamicCopy<IFormat<float>>,
  IReference
{
  public SharedPString Format;

  public void SafeSetReferenceID(int uid) => this.Format?.SafeSetReferenceID(uid);

  public IFormat<float> Copy()
  {
    FloatUnityFormat floatUnityFormat = ReferencePool.Acquire<FloatUnityFormat>();
    floatUnityFormat.Format = this.Format?.Copy();
    return (IFormat<float>) floatUnityFormat;
  }

  public void Clear()
  {
    SharedPString format = this.Format;
    if (format == null)
      return;
    ((IReference) format).Release();
  }

  public string Output(float input)
  {
    if (this.Format == null)
      return input.ToString("f2");
    string format = this.Format.GetValue();
    return input.ToString(format);
  }
}
