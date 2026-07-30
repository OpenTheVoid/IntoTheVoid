// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.BeginnerGuidance.IGuideMask
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.BeginnerGuidance;

internal interface IGuideMask
{
  void EnterMask(RectTransform maskTarget, ShadowWaySht shadowWaySht);

  void UpdateMask();

  void Exit();
}
