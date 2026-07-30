// Decompiled with JetBrains decompiler
// Type: Protos.SetWheelItemRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SetWheelItemRequest : 
  IMessage<SetWheelItemRequest>,
  IMessage,
  IEquatable<SetWheelItemRequest>,
  IDeepCloneable<SetWheelItemRequest>
{
  private static readonly MessageParser<SetWheelItemRequest> _parser = new MessageParser<SetWheelItemRequest>((Func<SetWheelItemRequest>) (() => new SetWheelItemRequest()));
  private UnknownFieldSet _unknownFields;
  public const int WheelItemsFieldNumber = 1;
  private WheelTypeData wheelItems_;

  [DebuggerNonUserCode]
  public static MessageParser<SetWheelItemRequest> Parser => SetWheelItemRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[161];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SetWheelItemRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SetWheelItemRequest()
  {
  }

  [DebuggerNonUserCode]
  public SetWheelItemRequest(SetWheelItemRequest other)
    : this()
  {
    this.wheelItems_ = other.wheelItems_ != null ? other.wheelItems_.Clone() : (WheelTypeData) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SetWheelItemRequest Clone() => new SetWheelItemRequest(this);

  [DebuggerNonUserCode]
  public WheelTypeData WheelItems
  {
    get => this.wheelItems_;
    set => this.wheelItems_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SetWheelItemRequest);

  [DebuggerNonUserCode]
  public bool Equals(SetWheelItemRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.WheelItems, (object) other.WheelItems) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.wheelItems_ != null)
      hashCode ^= this.WheelItems.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.wheelItems_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.WheelItems);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.wheelItems_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.WheelItems);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SetWheelItemRequest other)
  {
    if (other == null)
      return;
    if (other.wheelItems_ != null)
    {
      if (this.wheelItems_ == null)
        this.WheelItems = new WheelTypeData();
      this.WheelItems.MergeFrom(other.WheelItems);
    }
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
      {
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      }
      else
      {
        if (this.wheelItems_ == null)
          this.WheelItems = new WheelTypeData();
        input.ReadMessage((IMessage) this.WheelItems);
      }
    }
  }
}
