// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.UI.UIWindowVoice
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.UI;

[DisallowMultipleComponent]
public class UIWindowVoice : MonoBehaviour
{
  [SerializeField]
  public int openSoundResID;
  [SerializeField]
  public int closeSoundResID;
  [SerializeField]
  public int openSoundDelayTime;
  [SerializeField]
  public int closeSoundDelayTime;
}
