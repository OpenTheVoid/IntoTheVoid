// Decompiled with JetBrains decompiler
// Type: TPS.Runtime.WeaponNickNameEffect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace TPS.Runtime;

public class WeaponNickNameEffect : MonoBehaviour
{
  public Vector3 offset;
  private TextMeshPro[] tmps;
  private const string FontCn = "YunFengJingLongXingShu-2 SDF";
  private const string FontEn = "Oraqle-Script-3 SDF";

  private string GetNickName() => GameEntry.Lua.GetUserName();

  private void OnNickNameChange(object o) => this.ModifyEffectText();

  private void Awake()
  {
    this.tmps = this.GetComponentsInChildren<TextMeshPro>();
    if (this.tmps.Length == 0)
      LogManager.LogError($"武器签名特效{this.gameObject.name}上没有找到TextMeshPro组件");
    GlobalEvent.AddEvent("RenameEnums", new EventHandle(this.OnNickNameChange));
  }

  private void OnDestroy()
  {
    GlobalEvent.RemoveEvent("RenameEnums", new EventHandle(this.OnNickNameChange));
  }

  private void OnEnable() => this.ModifyEffectText();

  public void ModifyColor()
  {
  }

  private static string ApplyFont(string input, string font) => $"<font={font}>{input}</font>";

  private static bool IsEn(char ch)
  {
    if (ch >= 'a' && ch <= 'z' || ch >= 'A' && ch <= 'Z')
      return true;
    return ch >= '0' && ch <= '9';
  }

  private static string GetFont(char ch)
  {
    return WeaponNickNameEffect.IsEn(ch) ? "Oraqle-Script-3 SDF" : "YunFengJingLongXingShu-2 SDF";
  }

  public static string ParseTextFont(string input) => input;

  public void ModifyEffectText()
  {
    foreach (TMP_Text tmp in this.tmps)
      tmp.text = WeaponNickNameEffect.ParseTextFont(this.GetNickName());
  }
}
