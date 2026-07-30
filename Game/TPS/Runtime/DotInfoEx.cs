// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DotInfoEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public static class DotInfoEx
{
  public static void QuickSortByRemainTime(this List<DotInfo> dotInfos, int start, int end)
  {
    if (start >= end)
      return;
    DotInfo dotInfo = dotInfos[start];
    int index1 = start;
    int index2 = end;
    while (index1 < index2)
    {
      while (index1 < index2 && (double) dotInfos[index2].removeTimer >= (double) dotInfo.removeTimer)
        --index2;
      dotInfos[index1] = dotInfos[index2];
      while (index1 < index2 && (double) dotInfos[index1].removeTimer <= (double) dotInfo.removeTimer)
        ++index1;
      dotInfos[index2] = dotInfos[index1];
    }
    dotInfos[index1] = dotInfo;
    dotInfos.QuickSortByRemainTime(start, index1 - 1);
    dotInfos.QuickSortByRemainTime(index1 + 1, end);
  }
}
