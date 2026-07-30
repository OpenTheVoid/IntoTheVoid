// Decompiled with JetBrains decompiler
// Type: Guirao.UltimateTextDamage.IUITextDamageCanvas
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Guirao.UltimateTextDamage;

public interface IUITextDamageCanvas
{
  void InitCamera(Camera camera);

  void InitCanvas(Transform parent);

  void InitTextDamageType(List<TextDamageType> textTypes);

  UITextDamage ShowUIText(string text, Vector3 targetPos, string key = "default", float size = 1f);
}
