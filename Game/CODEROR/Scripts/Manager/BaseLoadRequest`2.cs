// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Manager.BaseLoadRequest`2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UI.ThreeDimensional;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Manager;

public abstract class BaseLoadRequest<TManager, TData>
{
  public int ResID;
  public IUIObject3DAnimInter AnimData;
  public I3DOtherLoadInfo OtherLoadInfo;
  public Action<GameObject> CallBack;
  public Action<TData> OnLoaded;
  public Action<string> OnError;

  public virtual void InitData(TManager manager)
  {
  }
}
