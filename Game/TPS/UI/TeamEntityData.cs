// Decompiled with JetBrains decompiler
// Type: TPS.UI.TeamEntityData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Threading;
using TPSFramework;
using UI.ThreeDimensional;
using UnityEngine;

#nullable disable
namespace TPS.UI;

public abstract class TeamEntityData : UIObject3DDataBase
{
  public int PosIndex;
  public Vector3 TeamCharaPos;
  public CancellationToken LoadToken;

  public virtual void SetToken(CancellationToken token) => this.LoadToken = token;

  public virtual void SetLoadData(
    int resID,
    int posIndex,
    Vector3 position,
    IUIObject3DAnimInter animaData,
    I3DOtherLoadInfo otherLoadInfo,
    Action<GameObject> callBack)
  {
    if (this.id == 0)
      this.id = EntityExtension.GenerateSerialId();
    this.PosIndex = posIndex;
    this.TeamCharaPos = position;
    string path = "";
    ResourceSheetMananger.GetPath(resID, ref path);
    this.SetLoadData(resID, path, new Vector3?(), (UIObject3DBase) null, animaData, otherLoadInfo, callBack);
  }
}
