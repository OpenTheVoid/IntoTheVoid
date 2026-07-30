// Decompiled with JetBrains decompiler
// Type: EasyGameStudio.Jeremy.Demo_control
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace EasyGameStudio.Jeremy;

public class Demo_control : MonoBehaviour
{
  public AudioSource audio_source;
  public AudioClip ka;
  public Text text_title;
  public string[] string_titles;
  public GameObject[] game_objects;
  private int index;

  private void Start() => this.index = 0;

  public void on_previous_btn()
  {
    --this.index;
    if (this.index <= -1)
      this.index = this.game_objects.Length - 1;
    for (int index = 0; index < this.game_objects.Length; ++index)
    {
      if (index == this.index)
      {
        this.game_objects[index].SetActive(true);
        this.text_title.text = this.string_titles[index];
      }
      else
        this.game_objects[index].SetActive(false);
    }
    this.audio_source.PlayOneShot(this.ka);
  }

  public void on_next_btn()
  {
    ++this.index;
    if (this.index >= this.game_objects.Length)
      this.index = 0;
    for (int index = 0; index < this.game_objects.Length; ++index)
    {
      if (index == this.index)
      {
        this.game_objects[index].SetActive(true);
        this.text_title.text = this.string_titles[index];
      }
      else
        this.game_objects[index].SetActive(false);
    }
    this.audio_source.PlayOneShot(this.ka);
  }
}
