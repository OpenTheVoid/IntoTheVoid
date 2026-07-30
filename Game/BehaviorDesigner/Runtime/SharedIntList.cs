// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.SharedIntList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace BehaviorDesigner.Runtime;

public class SharedIntList : SharedVariable<List<int>>
{
  public static implicit operator SharedIntList(List<int> value)
  {
    SharedIntList sharedIntList = new SharedIntList();
    sharedIntList.mValue = value;
    return sharedIntList;
  }
}
