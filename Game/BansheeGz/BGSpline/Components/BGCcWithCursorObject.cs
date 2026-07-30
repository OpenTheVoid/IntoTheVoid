// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Components.BGCcWithCursorObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Components;

public abstract class BGCcWithCursorObject : BGCcWithCursor
{
  private const string ErrorObjectNotSet = "Object To Manipulate is not set.";
  [SerializeField]
  [Tooltip("Object to manipulate.\r\n")]
  private Transform objectToManipulate;

  public Transform ObjectToManipulate
  {
    get => this.objectToManipulate;
    set => this.ParamChanged<Transform>(ref this.objectToManipulate, value);
  }

  public override string Error
  {
    get
    {
      return !((Object) this.objectToManipulate == (Object) null) ? (string) null : "Object To Manipulate is not set.";
    }
  }
}
