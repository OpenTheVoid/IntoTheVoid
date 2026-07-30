// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.UIFormHelperBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.UI;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public abstract class UIFormHelperBase : MonoBehaviour, IUIFormHelper
{
  public abstract object InstantiateUIForm(object uiFormAsset);

  public abstract IUIForm CreateUIForm(object uiFormInstance, IUIGroup uiGroup, object userData);

  public abstract void ReleaseUIForm(object uiFormAsset, object uiFormInstance);
}
