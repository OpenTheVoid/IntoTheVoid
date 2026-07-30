// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.PetHelpData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPSData;

#nullable disable
namespace UI.ThreeDimensional;

public struct PetHelpData : I3DOtherLoadInfo, IEquatable<PetHelpData>
{
  public float petScale;
  public int petID;
  public List<int> petAppearanceIDs;

  public int colorIndex { get; private set; }

  public int colorPetAppearanceID { get; private set; }

  public bool petLight { get; private set; }

  public PetHelpData(int petShtID, float scale, List<int> petAppearanceShtIDs, bool light = false)
  {
    this.petID = petShtID;
    this.petAppearanceIDs = petAppearanceShtIDs;
    this.petScale = scale;
    this.colorIndex = -1;
    this.petLight = light;
    this.colorPetAppearanceID = 0;
    this.SetColorIndex();
  }

  private void SetColorIndex()
  {
    if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) this.petAppearanceIDs))
      return;
    for (int index = this.petAppearanceIDs.Count - 1; index >= 0; --index)
    {
      PetAppearanceSht petAppearanceSht = Singleton<ExcelDataLoader>.instance.Get<PetAppearanceSht>(this.petAppearanceIDs[index]);
      if (petAppearanceSht != null && petAppearanceSht.PetPartType == PetPartType.Color)
      {
        int colorIndex = this.colorIndex;
        this.colorIndex = petAppearanceSht.ColorIndex - 1;
        this.colorPetAppearanceID = petAppearanceSht.ID;
        this.petAppearanceIDs.RemoveAt(index);
      }
    }
    int colorIndex1 = this.colorIndex;
  }

  public bool Equals(PetHelpData other)
  {
    List<int> petAppearanceIds1 = this.petAppearanceIDs;
    bool flag = petAppearanceIds1 != null && petAppearanceIds1.All<int>((Func<int, bool>) (x =>
    {
      List<int> petAppearanceIds2 = other.petAppearanceIDs;
      // ISSUE: explicit non-virtual call
      return petAppearanceIds2 != null && (petAppearanceIds2.Contains(x));
    }));
    return this.petID == other.petID & flag && other.petLight == this.petLight && other.colorIndex == this.colorIndex;
  }

  public override bool Equals(object obj) => obj is PetHelpData other && this.Equals(other);

  public override int GetHashCode()
  {
    HashCode hashCode = new HashCode();
    hashCode.Add<int>(this.petID);
    hashCode.Add<List<int>>(this.petAppearanceIDs);
    return hashCode.ToHashCode();
  }

  public static bool operator ==(PetHelpData left, PetHelpData right) => left.Equals(right);

  public static bool operator !=(PetHelpData left, PetHelpData right) => !left.Equals(right);

  public bool IsEmpty()
  {
    return this.petID == 0 && LinqExtensions.IsNullOrEmpty<int>((IList<int>) this.petAppearanceIDs);
  }
}
