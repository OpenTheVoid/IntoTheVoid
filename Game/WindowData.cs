// Decompiled with JetBrains decompiler
// Type: WindowData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class WindowData : 
  IOpenWindowData,
  IDynamicReference,
  IDynamicCopy<IOpenWindowData>,
  IReference
{
  public SharedPString dataKey;
  public SharedPInt dataValue;

  public void SafeSetReferenceID(int uid)
  {
    this.dataKey?.SafeSetReferenceID(uid);
    this.dataValue?.SafeSetReferenceID(uid);
  }

  public IOpenWindowData Copy()
  {
    WindowData windowData = ReferencePool.Acquire<WindowData>();
    windowData.dataKey = this.dataKey?.Copy();
    windowData.dataValue = this.dataValue?.Copy();
    return (IOpenWindowData) windowData;
  }

  public void Clear()
  {
    SharedPString dataKey = this.dataKey;
    if (dataKey != null)
      ((IReference) dataKey).Release();
    SharedPInt dataValue = this.dataValue;
    if (dataValue == null)
      return;
    ((IReference) dataValue).Release();
  }

  public void Modifier()
  {
  }
}
