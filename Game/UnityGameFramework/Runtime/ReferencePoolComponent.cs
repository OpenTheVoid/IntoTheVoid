// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ReferencePoolComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/ReferencePool")]
public sealed class ReferencePoolComponent : GameFrameworkComponent
{
  [SerializeField]
  private ReferenceStrictCheckType m_EnableStrictCheck;

  public bool EnableStrictCheck
  {
    get => ReferencePool.EnableStrictCheck;
    set
    {
      ReferencePool.EnableStrictCheck = value;
      int num = value ? 1 : 0;
    }
  }

  protected override void Awake() => base.Awake();

  private void Start()
  {
    switch (this.m_EnableStrictCheck)
    {
      case ReferenceStrictCheckType.AlwaysEnable:
        this.EnableStrictCheck = true;
        break;
      case ReferenceStrictCheckType.OnlyEnableWhenDevelopment:
        this.EnableStrictCheck = Debug.isDebugBuild;
        break;
      case ReferenceStrictCheckType.OnlyEnableInEditor:
        this.EnableStrictCheck = Application.isEditor;
        break;
      default:
        this.EnableStrictCheck = false;
        break;
    }
  }
}
