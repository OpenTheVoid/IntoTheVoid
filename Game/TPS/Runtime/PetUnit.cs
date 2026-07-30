// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.PetUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime;

public class PetUnit : AlliedUnit
{
  public PetSht PetSht { get; set; }

  public PetAppearanceSht BodyAppearanceSht { get; set; }

  public List<PetAppearanceSht> OtherPetAppearanceSht { get; set; }

  public int PetID { get; set; }

  public bool Light { get; set; }

  public float Scale { get; set; }

  public int ColorIndex { get; set; }

  public override void OnInit()
  {
    this.PetSht = Singleton<ExcelDataLoader>.GetInstance().Get<PetSht>(this.PetID);
    base.OnInit();
  }
}
