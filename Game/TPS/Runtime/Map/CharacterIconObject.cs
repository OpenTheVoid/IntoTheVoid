// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.CharacterIconObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Map;

public class CharacterIconObject : IconObject
{
  private MapIconData _charDirIcon;
  private readonly string characterDirIcon = "UI/Prefab/MiniMap/Direction";

  public override void Clear()
  {
    base.Clear();
    MapIconData charDirIcon = this._charDirIcon;
    if (charDirIcon != null)
      ((IReference) charDirIcon).Release();
    this._charDirIcon = (MapIconData) null;
  }

  protected override void CreateIcon(
    int resID,
    Transform parent,
    TPSFramework.CreateBeObjectSuccessCallback callBack = null)
  {
    base.CreateIcon(resID, parent, callBack);
    this._charDirIcon = EntityExtension.ShowMapIcon(this.characterDirIcon, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      if ((Object) entity.transform.parent != (Object) parent)
        entity.transform.SetParent(parent);
      entity.transform.localPosition = Vector3.zero;
      entity.transform.localScale = Vector3.one;
    }));
  }

  public override void UpdatePos(
    Vector3 characterPos,
    float scale,
    float width,
    float height,
    float offsetAngle)
  {
    SelfUnit character = Singleton<CharacterManager>.GetInstance().Character;
    if (character == null || character.Invalid() || (Object) character.beObject == (Object) null)
      return;
    this.SetEulerAngles(new Vector3(0.0f, 0.0f, -character.beObject.transform.eulerAngles.y));
    if ((Object) this.iconData?.BeObject != (Object) null)
      this.iconData.BeObject.transform.SetAsLastSibling();
    if (this._charDirIcon == null)
      return;
    Quaternion crossHairDirection = Singleton<CameraManager>.GetInstance().CameraController.GetCrossHairDirection(1f);
    if (!((Object) this._charDirIcon?.BeObject != (Object) null))
      return;
    this._charDirIcon.BeObject.transform.localEulerAngles = new Vector3(0.0f, 0.0f, -crossHairDirection.eulerAngles.y);
  }
}
