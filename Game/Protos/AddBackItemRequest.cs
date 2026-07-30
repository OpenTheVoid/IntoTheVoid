// Decompiled with JetBrains decompiler
// Type: Protos.AddBackItemRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class AddBackItemRequest : 
  IMessage<AddBackItemRequest>,
  IMessage,
  IEquatable<AddBackItemRequest>,
  IDeepCloneable<AddBackItemRequest>
{
  private static readonly MessageParser<AddBackItemRequest> _parser = new MessageParser<AddBackItemRequest>((Func<AddBackItemRequest>) (() => new AddBackItemRequest()));
  private UnknownFieldSet _unknownFields;
  public const int AddIDFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_addID_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> addID_ = new RepeatedField<int>();
  public const int AddCountFieldNumber = 2;
  private int addCount_;
  public const int TypeFieldNumber = 3;
  private AddItemType type_;

  [DebuggerNonUserCode]
  public static MessageParser<AddBackItemRequest> Parser => AddBackItemRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[84];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => AddBackItemRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public AddBackItemRequest()
  {
  }

  [DebuggerNonUserCode]
  public AddBackItemRequest(AddBackItemRequest other)
    : this()
  {
    this.addID_ = other.addID_.Clone();
    this.addCount_ = other.addCount_;
    this.type_ = other.type_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public AddBackItemRequest Clone() => new AddBackItemRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> AddID => this.addID_;

  [DebuggerNonUserCode]
  public int AddCount
  {
    get => this.addCount_;
    set => this.addCount_ = value;
  }

  [DebuggerNonUserCode]
  public AddItemType Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as AddBackItemRequest);

  [DebuggerNonUserCode]
  public bool Equals(AddBackItemRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.addID_.Equals(other.addID_) && this.AddCount == other.AddCount && this.Type == other.Type && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.addID_.GetHashCode();
    if (this.AddCount != 0)
      hashCode ^= this.AddCount.GetHashCode();
    if (this.Type != AddItemType.Item)
      hashCode ^= this.Type.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.addID_.WriteTo(output, AddBackItemRequest._repeated_addID_codec);
    if (this.AddCount != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.AddCount);
    }
    if (this.Type != AddItemType.Item)
    {
      output.WriteRawTag((byte) 24);
      output.WriteEnum((int) this.Type);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.addID_.CalculateSize(AddBackItemRequest._repeated_addID_codec);
    if (this.AddCount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.AddCount);
    if (this.Type != AddItemType.Item)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Type);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(AddBackItemRequest other)
  {
    if (other == null)
      return;
    this.addID_.Add((IEnumerable<int>) other.addID_);
    if (other.AddCount != 0)
      this.AddCount = other.AddCount;
    if (other.Type != AddItemType.Item)
      this.Type = other.Type;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 8:
        case 10:
          this.addID_.AddEntriesFrom(input, AddBackItemRequest._repeated_addID_codec);
          continue;
        case 16 /*0x10*/:
          this.AddCount = input.ReadInt32();
          continue;
        case 24:
          this.Type = (AddItemType) input.ReadEnum();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
