// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.ListValue
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;

#nullable disable
namespace Ink.Runtime;

public class ListValue : Value<InkList>
{
  public override ValueType valueType => ValueType.List;

  public override bool isTruthy => this.value.Count > 0;

  public override Value Cast(ValueType newType)
  {
    switch (newType)
    {
      case ValueType.Int:
        KeyValuePair<InkListItem, int> maxItem1 = this.value.maxItem;
        return maxItem1.Key.isNull ? (Value) new IntValue(0) : (Value) new IntValue(maxItem1.Value);
      case ValueType.Float:
        KeyValuePair<InkListItem, int> maxItem2 = this.value.maxItem;
        return maxItem2.Key.isNull ? (Value) new FloatValue(0.0f) : (Value) new FloatValue((float) maxItem2.Value);
      case ValueType.String:
        KeyValuePair<InkListItem, int> maxItem3 = this.value.maxItem;
        return maxItem3.Key.isNull ? (Value) new StringValue("") : (Value) new StringValue(maxItem3.Key.ToString());
      default:
        if (newType == this.valueType)
          return (Value) this;
        throw this.BadCastException(newType);
    }
  }

  public ListValue()
    : base((InkList) null)
  {
    this.value = new InkList();
  }

  public ListValue(InkList list)
    : base((InkList) null)
  {
    this.value = new InkList(list);
  }

  public ListValue(InkListItem singleItem, int singleValue)
    : base((InkList) null)
  {
    InkList inkList = new InkList();
    inkList.Add(singleItem, singleValue);
    this.value = inkList;
  }

  public static void RetainListOriginsForAssignment(Object oldValue, Object newValue)
  {
    ListValue listValue1 = oldValue as ListValue;
    ListValue listValue2 = newValue as ListValue;
    if (!(bool) (Object) listValue1 || !(bool) (Object) listValue2 || listValue2.value.Count != 0)
      return;
    listValue2.value.SetInitialOriginNames(listValue1.value.originNames);
  }
}
