// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.IntUnityFormat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class IntUnityFormat : IFormat<int>, IDynamicReference, IDynamicCopy<IFormat<int>>, IReference
{
  public SharedPString Format;

  public void SafeSetReferenceID(int uid) => this.Format?.SafeSetReferenceID(uid);

  public IFormat<int> Copy()
  {
    IntUnityFormat intUnityFormat = ReferencePool.Acquire<IntUnityFormat>();
    intUnityFormat.Format = this.Format?.Copy();
    return (IFormat<int>) intUnityFormat;
  }

  public void Clear()
  {
    SharedPString format = this.Format;
    if (format == null)
      return;
    ((IReference) format).Release();
  }

  public string Output(int input)
  {
    if (this.Format == null)
      return input.ToString();
    string format = this.Format.GetValue();
    return input.ToString(format);
  }
}
