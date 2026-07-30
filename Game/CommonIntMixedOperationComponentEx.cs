// Decompiled with JetBrains decompiler
// Type: CommonIntMixedOperationComponentEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public static class CommonIntMixedOperationComponentEx
{
  public static void SafeSetReferenceID(this List<IMixedOperation> list, int uid)
  {
    foreach (IDynamicReference dynamicReference in list)
      dynamicReference.SafeSetReferenceID(uid);
  }

  public static List<IMixedOperation> Copy(this List<IMixedOperation> list)
  {
    List<IMixedOperation> mixedOperationList = new List<IMixedOperation>();
    foreach (IDynamicCopy<IMixedOperation> dynamicCopy in list)
    {
      IMixedOperation mixedOperation = dynamicCopy.Copy();
      mixedOperationList.Add(mixedOperation);
    }
    return mixedOperationList;
  }

  public static void Release(this List<IMixedOperation> list)
  {
    if (list == null)
      return;
    foreach (IMixedOperation reference in list)
    {
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}
