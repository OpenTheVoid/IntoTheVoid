// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.ResistWeaknessPredict
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class ResistWeaknessPredict : IGameObjectPredict
{
  public ElementFlag elementFlag;

  protected override bool _invoke(GameObject obj) => false;

  public override void Clear()
  {
  }

  public override void SafeSetReferenceID(int UID)
  {
  }

  public override IGameObjectPredict Copy()
  {
    ResistWeaknessPredict resistWeaknessPredict = ReferencePool.Acquire<ResistWeaknessPredict>();
    resistWeaknessPredict.m_Reverse = this.m_Reverse;
    resistWeaknessPredict.elementFlag = this.elementFlag;
    return (IGameObjectPredict) resistWeaknessPredict;
  }
}
