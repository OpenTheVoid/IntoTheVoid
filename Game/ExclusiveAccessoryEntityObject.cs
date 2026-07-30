// Decompiled with JetBrains decompiler
// Type: ExclusiveAccessoryEntityObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
public class ExclusiveAccessoryEntityObject : ShowModelObjectBase
{
  public int suitID { get; private set; }

  public int accessoryIndex { get; private set; }

  public int frameAccShtID { get; private set; }

  protected internal override void OnInit(object userData)
  {
    if (userData is CommonAccessoryData commonAccessoryData)
    {
      this.suitID = commonAccessoryData.SuitID;
      this.accessoryIndex = commonAccessoryData.CommonAccessoryIndex;
      this.frameAccShtID = commonAccessoryData.FrameAccShtID;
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
      this.accessoryIndex = commonAccessoryData.CommonAccessoryIndex;
      this.frameAccShtID = commonAccessoryData.FrameAccShtID;
    }
    else
      LogManager.LogError("AccessoryEntityObject OnInit userData is not CommonAccessoryData");
    base.OnShow(userData);
  }
}
