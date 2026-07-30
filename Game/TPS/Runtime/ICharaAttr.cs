// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ICharaAttr
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;

#nullable disable
namespace TPS.RunTime;

public interface ICharaAttr
{
  bool RecalculateFrameAttr(FrameSht frameSht);

  bool RecalculateWeaponAttr(WeaponSht weaponSht, int weaponLv);

  void RecalculateModData();

  float GetWpElementBuffMultVal();
}
