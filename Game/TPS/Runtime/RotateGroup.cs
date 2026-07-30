// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.RotateGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class RotateGroup
{
  private List<RotateEntity> entityList = new List<RotateEntity>();
  private bool dirty;

  public RotateGroup(int uid, RotateData data)
  {
    this.entityList = new List<RotateEntity>();
    this.Register(uid, data);
  }

  public void Register(int uid, RotateData data)
  {
    this.entityList.Add(new RotateEntity(uid, data));
    this.dirty = true;
  }

  public void UnRegister(int uid)
  {
    for (int index = this.entityList.Count - 1; index >= 0; --index)
    {
      if (this.entityList[index].Uid == uid)
        this.entityList.RemoveAt(index);
    }
    this.dirty = true;
  }

  public void Update()
  {
    if (this.entityList == null)
      return;
    if (this.dirty)
    {
      int count = this.entityList.Count;
      if (count > 1)
      {
        RotateEntity entity = this.entityList[0];
        Vector3 curOffset = entity.CurOffset;
        int num1 = 360 / count;
        float num2 = Vector3.Angle(entity.startOffset, curOffset);
        for (int index = 0; index < count; ++index)
          this.entityList[index].Sort(index, (float) (num1 * index) + num2);
      }
      this.dirty = false;
    }
    else
    {
      foreach (RotateEntity entity in this.entityList)
        entity.Update();
    }
  }
}
