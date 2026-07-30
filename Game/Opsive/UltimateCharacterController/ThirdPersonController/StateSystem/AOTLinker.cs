// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.StateSystem.AOTLinker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.ThirdPersonController.Character;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.StateSystem;

public class AOTLinker : MonoBehaviour
{
  public void Linker()
  {
    Preset.GenericDelegate<PerspectiveMonitor.ObjectDeathVisiblity> genericDelegate = new Preset.GenericDelegate<PerspectiveMonitor.ObjectDeathVisiblity>();
    Func<PerspectiveMonitor.ObjectDeathVisiblity> func = (Func<PerspectiveMonitor.ObjectDeathVisiblity>) (() => PerspectiveMonitor.ObjectDeathVisiblity.AllInvisible);
    Action<PerspectiveMonitor.ObjectDeathVisiblity> action = (Action<PerspectiveMonitor.ObjectDeathVisiblity>) (value => { });
  }
}
