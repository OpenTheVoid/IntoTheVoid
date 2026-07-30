// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.CharaAccessoryData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using XLua;

#nullable disable
namespace UI.ThreeDimensional;

[LuaCallCSharp(GenFlag.No)]
[GCOptimize(OptimizeFlag.Default)]
public struct CharaAccessoryData
{
  public int accessory1ShtID;
  public int accessory2ShtID;
  public int accessory3ShtID;
  public int accessory4ShtID;
  public int accessory5ShtID;
  public int accessory6ShtID;
  public int accessory7ShtID;
  public int accessory8ShtID;
  public int helmetShtID;
  public int tailShtID;
  public int cloakShtID;
  public int circletShtID;
  public int afterimageShtID;
  public int suspensionShtID;
  public int phantomShtID;
  public int wingShtID;

  public bool existAccessory
  {
    get
    {
      return this.accessory1ShtID > 0 || this.accessory2ShtID > 0 || this.accessory3ShtID > 0 || this.accessory4ShtID > 0 || this.accessory5ShtID > 0 || this.accessory6ShtID > 0 || this.accessory7ShtID > 0 || this.accessory8ShtID > 0;
    }
  }

  public bool existCommonAccessory
  {
    get
    {
      return this.helmetShtID > 0 || this.tailShtID > 0 || this.cloakShtID > 0 || this.circletShtID > 0 || this.afterimageShtID > 0 || this.suspensionShtID > 0 || this.phantomShtID > 0 || this.wingShtID > 0;
    }
  }

  public bool IsEmpty() => !this.existAccessory && !this.existCommonAccessory;
}
