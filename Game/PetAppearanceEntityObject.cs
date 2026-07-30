// Decompiled with JetBrains decompiler
// Type: PetAppearanceEntityObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
public class PetAppearanceEntityObject : ShowModelObjectBase
{
  public int petShtID { get; private set; }

  public int petAppearaneShtID { get; private set; }

  protected internal override void OnInit(object userData)
  {
    if (userData is CommonAppearanceData commonAppearanceData)
    {
      this.petShtID = commonAppearanceData.petID;
      this.petAppearaneShtID = commonAppearanceData.petAppearanceID;
    }
    else
      LogManager.LogError("PetAppearanceEntityObject OnInit userData is not CommonAppearanceData");
    base.OnInit(userData);
  }

  protected internal override void OnShow(object userData)
  {
    if (userData is CommonAppearanceData commonAppearanceData)
    {
      this.petShtID = commonAppearanceData.petID;
      this.petAppearaneShtID = commonAppearanceData.petAppearanceID;
    }
    else
      LogManager.LogError("PetAppearanceEntityObject OnShow userData is not CommonAppearanceData");
    base.OnShow(userData);
  }
}
