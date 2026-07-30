// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BuffIconManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Battle;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class BuffIconManager : BattleSingletonBase<BuffIconManager>
{
  public override void Init()
  {
    base.Init();
    this.PreloadBuffIcon();
    this.PreloadDotIcon();
  }

  public override void UnInit() => base.UnInit();

  private void PreloadBuffIcon()
  {
    string path = "";
    if (!ResourceSheetMananger.GetPath(61266031, ref path))
      return;
    for (int index = 0; index < 20; ++index)
      EntityExtension.PreloadBuffIcon(path);
  }

  private void PreloadDotIcon()
  {
    string path = "";
    if (!ResourceSheetMananger.GetPath(61266029, ref path))
      return;
    for (int index = 0; index < 20; ++index)
      EntityExtension.PreloadDotIcon(path);
  }

  private BuffIconData CreateBuffIcon(string path, TPSFramework.CreateBeObjectSuccessCallback callback = null)
  {
    return EntityExtension.ShowBuffIcon(path, callback);
  }

  private DotIconData CreateDotIcon(string path, TPSFramework.CreateBeObjectSuccessCallback callback = null)
  {
    return EntityExtension.ShowDotIcon(path, callback);
  }

  public BuffIconData CreateBuffIcon(
    Transform parent,
    int iconID,
    int buffLayer,
    TPSFramework.CreateBeObjectSuccessCallback callback = null)
  {
    string path = "";
    if (!ResourceSheetMananger.GetPath(61266031, ref path))
      return (BuffIconData) null;
    BuffIconData buffIcon = this.CreateBuffIcon(path, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      entity.transform.SetParent(parent);
      entity.transform.SetLocalPositionAndRotation(entity.transform.localPosition.WithZ(0.0f), Quaternion.identity);
      entity.transform.localScale = Vector3.one;
      if (entity is BuffIconObject buffIconObject2)
        buffIconObject2.SetIcon(iconID);
      TPSFramework.CreateBeObjectSuccessCallback objectSuccessCallback = callback;
      if (objectSuccessCallback == null)
        return;
      objectSuccessCallback(entity);
    }));
    buffIcon.Update(buffLayer);
    return buffIcon;
  }

  public DotIconData CreateDotIcon(
    Transform parent,
    ElementFlag elementFlag,
    int buffLayer,
    TPSFramework.CreateBeObjectSuccessCallback callback = null)
  {
    string path = "";
    if (!ResourceSheetMananger.GetPath(61266029, ref path))
      return (DotIconData) null;
    DotIconData dotIcon = this.CreateDotIcon(path, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      entity.transform.SetParent(parent);
      entity.transform.SetLocalPositionAndRotation(entity.transform.localPosition.WithZ(0.0f), Quaternion.identity);
      entity.transform.localScale = Vector3.one;
      if (entity is DotIconObject dotIconObject2)
        dotIconObject2.SetElementFlag(elementFlag);
      TPSFramework.CreateBeObjectSuccessCallback objectSuccessCallback = callback;
      if (objectSuccessCallback == null)
        return;
      objectSuccessCallback(entity);
    }));
    dotIcon.Update(buffLayer);
    return dotIcon;
  }
}
