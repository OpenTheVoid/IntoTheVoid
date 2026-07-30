// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.FancyCellGroup`2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Linq;

#nullable disable
namespace UnityEngine.UI.Extensions;

public abstract class FancyCellGroup<TItemData, TContext> : FancyCell<TItemData[], TContext> where TContext : class, IFancyCellGroupContext, new()
{
  protected virtual FancyCell<TItemData, TContext>[] Cells { get; private set; }

  protected virtual FancyCell<TItemData, TContext>[] InstantiateCells()
  {
    return Enumerable.Range(0, this.Context.GetGroupCount()).Select<int, GameObject>((Func<int, GameObject>) (_ => UnityEngine.Object.Instantiate<GameObject>(this.Context.CellTemplate, this.transform))).Select<GameObject, FancyCell<TItemData, TContext>>((Func<GameObject, FancyCell<TItemData, TContext>>) (x => x.GetComponent<FancyCell<TItemData, TContext>>())).ToArray<FancyCell<TItemData, TContext>>();
  }

  public override void Initialize()
  {
    this.Cells = this.InstantiateCells();
    for (int index = 0; index < this.Cells.Length; ++index)
    {
      this.Cells[index].SetContext(this.Context);
      this.Cells[index].Initialize();
    }
  }

  public override void UpdateContent(TItemData[] contents)
  {
    int num = this.Index * this.Context.GetGroupCount();
    for (int index = 0; index < this.Cells.Length; ++index)
    {
      this.Cells[index].Index = index + num;
      this.Cells[index].SetVisible(index < contents.Length);
      if (this.Cells[index].IsVisible)
        this.Cells[index].UpdateContent(contents[index]);
    }
  }

  public override void UpdatePosition(float position)
  {
    for (int index = 0; index < this.Cells.Length; ++index)
      this.Cells[index].UpdatePosition(position);
  }
}
