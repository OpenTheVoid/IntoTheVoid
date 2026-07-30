// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.Data.GeneralSettingsData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace JahroConsole.Core.Data;

[Serializable]
internal class GeneralSettingsData
{
  [SerializeField]
  internal Vector2 WindowAnchoredPosition;
  [SerializeField]
  internal Vector2 WindowSize;
  [SerializeField]
  internal bool Fullscreen = true;
  [SerializeField]
  internal Vector2 OpenButtonPosition;
  [SerializeField]
  internal string Mode;
  [SerializeField]
  internal bool filterDebug = true;
  [SerializeField]
  internal bool filterWarning = true;
  [SerializeField]
  internal bool filterError = true;
  [SerializeField]
  internal bool filterCommands = true;
  [SerializeField]
  internal float scale = 0.75f;
}
