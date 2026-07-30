// Decompiled with JetBrains decompiler
// Type: CityInteractants.NPCStateData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Google.Protobuf.Collections;
using System.Collections.Generic;

#nullable disable
namespace CityInteractants;

public class NPCStateData : IReference
{
  public int linkEntity;
  public List<int> ink = new List<int>();
  public int AreaIndex;
  public bool isActivated;
  public int[] LinkResID;
  public RepeatedField<int> StateIDList = new RepeatedField<int>();

  public void Clear()
  {
    this.linkEntity = 0;
    this.ink.Clear();
    this.AreaIndex = 0;
    this.isActivated = false;
    this.LinkResID = (int[]) null;
    this.StateIDList.Clear();
  }
}
