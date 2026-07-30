// Decompiled with JetBrains decompiler
// Type: Protos.ModChangeResponse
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

public sealed class ModChangeResponse : 
  IMessage<ModChangeResponse>,
  IMessage,
  IEquatable<ModChangeResponse>,
  IDeepCloneable<ModChangeResponse>
{
  private static readonly MessageParser<ModChangeResponse> _parser = new MessageParser<ModChangeResponse>((Func<ModChangeResponse>) (() => new ModChangeResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ModInfoFromFieldNumber = 1;
  private ModChangeInfo modInfoFrom_;
  public const int ModInfoToFieldNumber = 2;
  private ModChangeInfo modInfoTo_;
  public const int ModPackItemsFieldNumber = 3;
  private static readonly FieldCodec<ModPackItem> _repeated_modPackItems_codec = FieldCodec.ForMessage<ModPackItem>(26U, ModPackItem.Parser);
  private readonly RepeatedField<ModPackItem> modPackItems_ = new RepeatedField<ModPackItem>();
  public const int ItemsFieldNumber = 4;
  private ItemList items_;

  [DebuggerNonUserCode]
  public static MessageParser<ModChangeResponse> Parser => ModChangeResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ModReflection.Descriptor.MessageTypes[8];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ModChangeResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ModChangeResponse()
  {
  }

  [DebuggerNonUserCode]
  public ModChangeResponse(ModChangeResponse other)
    : this()
  {
    this.modInfoFrom_ = other.modInfoFrom_ != null ? other.modInfoFrom_.Clone() : (ModChangeInfo) null;
    this.modInfoTo_ = other.modInfoTo_ != null ? other.modInfoTo_.Clone() : (ModChangeInfo) null;
    this.modPackItems_ = other.modPackItems_.Clone();
    this.items_ = other.items_ != null ? other.items_.Clone() : (ItemList) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ModChangeResponse Clone() => new ModChangeResponse(this);

  [DebuggerNonUserCode]
  public ModChangeInfo ModInfoFrom
  {
    get => this.modInfoFrom_;
    set => this.modInfoFrom_ = value;
  }

  [DebuggerNonUserCode]
  public ModChangeInfo ModInfoTo
  {
    get => this.modInfoTo_;
    set => this.modInfoTo_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<ModPackItem> ModPackItems => this.modPackItems_;

  [DebuggerNonUserCode]
  public ItemList Items
  {
    get => this.items_;
    set => this.items_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ModChangeResponse);

  [DebuggerNonUserCode]
  public bool Equals(ModChangeResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.ModInfoFrom, (object) other.ModInfoFrom) && object.Equals((object) this.ModInfoTo, (object) other.ModInfoTo) && this.modPackItems_.Equals(other.modPackItems_) && object.Equals((object) this.Items, (object) other.Items) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.modInfoFrom_ != null)
      num ^= this.ModInfoFrom.GetHashCode();
    if (this.modInfoTo_ != null)
      num ^= this.ModInfoTo.GetHashCode();
    int hashCode = num ^ this.modPackItems_.GetHashCode();
    if (this.items_ != null)
      hashCode ^= this.Items.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.modInfoFrom_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.ModInfoFrom);
    }
    if (this.modInfoTo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.ModInfoTo);
    }
    this.modPackItems_.WriteTo(output, ModChangeResponse._repeated_modPackItems_codec);
    if (this.items_ != null)
    {
      output.WriteRawTag((byte) 34);
      output.WriteMessage((IMessage) this.Items);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.modInfoFrom_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.ModInfoFrom);
    if (this.modInfoTo_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.ModInfoTo);
    int size = num + this.modPackItems_.CalculateSize(ModChangeResponse._repeated_modPackItems_codec);
    if (this.items_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Items);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ModChangeResponse other)
  {
    if (other == null)
      return;
    if (other.modInfoFrom_ != null)
    {
      if (this.modInfoFrom_ == null)
        this.ModInfoFrom = new ModChangeInfo();
      this.ModInfoFrom.MergeFrom(other.ModInfoFrom);
    }
    if (other.modInfoTo_ != null)
    {
      if (this.modInfoTo_ == null)
        this.ModInfoTo = new ModChangeInfo();
      this.ModInfoTo.MergeFrom(other.ModInfoTo);
    }
    this.modPackItems_.Add((IEnumerable<ModPackItem>) other.modPackItems_);
    if (other.items_ != null)
    {
      if (this.items_ == null)
        this.Items = new ItemList();
      this.Items.MergeFrom(other.Items);
    }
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
        case 10:
          if (this.modInfoFrom_ == null)
            this.ModInfoFrom = new ModChangeInfo();
          input.ReadMessage((IMessage) this.ModInfoFrom);
          continue;
        case 18:
          if (this.modInfoTo_ == null)
            this.ModInfoTo = new ModChangeInfo();
          input.ReadMessage((IMessage) this.ModInfoTo);
          continue;
        case 26:
          this.modPackItems_.AddEntriesFrom(input, ModChangeResponse._repeated_modPackItems_codec);
          continue;
        case 34:
          if (this.items_ == null)
            this.Items = new ItemList();
          input.ReadMessage((IMessage) this.Items);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
