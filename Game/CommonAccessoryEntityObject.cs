// Decompiled with JetBrains decompiler
// Type: CommonAccessoryEntityObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
public class CommonAccessoryEntityObject : ShowModelObjectBase
{
  public int suitID { get; private set; }

  public int commonAccessoryIndex { get; private set; }

  public int accessoryType { get; private set; }

  public int resourceID { get; private set; }

  protected internal override void OnInit(object userData)
  {
    if (userData is CommonAccessoryData commonAccessoryData)
    {
      this.suitID = commonAccessoryData.SuitID;
      this.commonAccessoryIndex = commonAccessoryData.CommonAccessoryIndex;
      this.resourceID = commonAccessoryData.ResID;
      this.accessoryType = commonAccessoryData.AccessoryType;
    }
    else
      LogManager.LogError("CommonAccessoryEntityObject OnInit userData is not CommonAccessoryData");
    base.OnInit(userData);
  }

  protected internal override void OnShow(object userData)
  {
    if (userData is CommonAccessoryData commonAccessoryData)
    {
      this.suitID = commonAccessoryData.SuitID;
      this.commonAccessoryIndex = commonAccessoryData.CommonAccessoryIndex;
      this.resourceID = commonAccessoryData.ResID;
    }
    else
      LogManager.LogError("CommonAccessoryEntityObject OnInit userData is not CommonAccessoryData");
    base.OnShow(userData);
  }
}
