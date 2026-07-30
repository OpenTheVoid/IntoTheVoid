// Decompiled with JetBrains decompiler
// Type: Protos.ModAllUnloadResponse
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

public sealed class ModAllUnloadResponse : 
  IMessage<ModAllUnloadResponse>,
  IMessage,
  IEquatable<ModAllUnloadResponse>,
  IDeepCloneable<ModAllUnloadResponse>
{
  private static readonly MessageParser<ModAllUnloadResponse> _parser = new MessageParser<ModAllUnloadResponse>((Func<ModAllUnloadResponse>) (() => new ModAllUnloadResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ModSeqIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_modSeqIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> modSeqIDs_ = new RepeatedField<int>();
  public const int ItemsFieldNumber = 2;
  private ItemList items_;

  [DebuggerNonUserCode]
  public static MessageParser<ModAllUnloadResponse> Parser => ModAllUnloadResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ModReflection.Descriptor.MessageTypes[5];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ModAllUnloadResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ModAllUnloadResponse()
  {
  }

  [DebuggerNonUserCode]
  public ModAllUnloadResponse(ModAllUnloadResponse other)
    : this()
  {
    this.modSeqIDs_ = other.modSeqIDs_.Clone();
    this.items_ = other.items_ != null ? other.items_.Clone() : (ItemList) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ModAllUnloadResponse Clone() => new ModAllUnloadResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> ModSeqIDs => this.modSeqIDs_;

  [DebuggerNonUserCode]
  public ItemList Items
  {
    get => this.items_;
    set => this.items_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ModAllUnloadResponse);

  [DebuggerNonUserCode]
  public bool Equals(ModAllUnloadResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.modSeqIDs_.Equals(other.modSeqIDs_) && object.Equals((object) this.Items, (object) other.Items) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.modSeqIDs_.GetHashCode();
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
    this.modSeqIDs_.WriteTo(output, ModAllUnloadResponse._repeated_modSeqIDs_codec);
    if (this.items_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.Items);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.modSeqIDs_.CalculateSize(ModAllUnloadResponse._repeated_modSeqIDs_codec);
    if (this.items_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Items);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ModAllUnloadResponse other)
  {
    if (other == null)
      return;
    this.modSeqIDs_.Add((IEnumerable<int>) other.modSeqIDs_);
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
        case 8:
        case 10:
          this.modSeqIDs_.AddEntriesFrom(input, ModAllUnloadResponse._repeated_modSeqIDs_codec);
          continue;
        case 18:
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
