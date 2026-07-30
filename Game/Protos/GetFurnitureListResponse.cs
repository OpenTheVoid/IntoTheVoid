// Decompiled with JetBrains decompiler
// Type: Protos.GetFurnitureListResponse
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

public sealed class GetFurnitureListResponse : 
  IMessage<GetFurnitureListResponse>,
  IMessage,
  IEquatable<GetFurnitureListResponse>,
  IDeepCloneable<GetFurnitureListResponse>
{
  private static readonly MessageParser<GetFurnitureListResponse> _parser = new MessageParser<GetFurnitureListResponse>((Func<GetFurnitureListResponse>) (() => new GetFurnitureListResponse()));
  private UnknownFieldSet _unknownFields;
  public const int FurnitureItemListFieldNumber = 1;
  private static readonly FieldCodec<FurnitureItem> _repeated_furnitureItemList_codec = FieldCodec.ForMessage<FurnitureItem>(10U, FurnitureItem.Parser);
  private readonly RepeatedField<FurnitureItem> furnitureItemList_ = new RepeatedField<FurnitureItem>();

  [DebuggerNonUserCode]
  public static MessageParser<GetFurnitureListResponse> Parser => GetFurnitureListResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => FurnitureReflection.Descriptor.MessageTypes[3];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetFurnitureListResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetFurnitureListResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetFurnitureListResponse(GetFurnitureListResponse other)
    : this()
  {
    this.furnitureItemList_ = other.furnitureItemList_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetFurnitureListResponse Clone() => new GetFurnitureListResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<FurnitureItem> FurnitureItemList => this.furnitureItemList_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetFurnitureListResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetFurnitureListResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.furnitureItemList_.Equals(other.furnitureItemList_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.furnitureItemList_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.furnitureItemList_.WriteTo(output, GetFurnitureListResponse._repeated_furnitureItemList_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.furnitureItemList_.CalculateSize(GetFurnitureListResponse._repeated_furnitureItemList_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetFurnitureListResponse other)
  {
    if (other == null)
      return;
    this.furnitureItemList_.Add((IEnumerable<FurnitureItem>) other.furnitureItemList_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.furnitureItemList_.AddEntriesFrom(input, GetFurnitureListResponse._repeated_furnitureItemList_codec);
    }
  }
}
