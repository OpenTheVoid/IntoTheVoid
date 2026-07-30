// Decompiled with JetBrains decompiler
// Type: Protos.ModUnloadResponse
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

public sealed class ModUnloadResponse : 
  IMessage<ModUnloadResponse>,
  IMessage,
  IEquatable<ModUnloadResponse>,
  IDeepCloneable<ModUnloadResponse>
{
  private static readonly MessageParser<ModUnloadResponse> _parser = new MessageParser<ModUnloadResponse>((Func<ModUnloadResponse>) (() => new ModUnloadResponse()));
  private UnknownFieldSet _unknownFields;
  public const int CarrierSeqIDFieldNumber = 1;
  private int carrierSeqID_;
  public const int ModInfosFieldNumber = 2;
  private static readonly FieldCodec<LoadModInfo> _repeated_modInfos_codec = FieldCodec.ForMessage<LoadModInfo>(18U, LoadModInfo.Parser);
  private readonly RepeatedField<LoadModInfo> modInfos_ = new RepeatedField<LoadModInfo>();
  public const int GroupIDFieldNumber = 3;
  private int groupID_;
  public const int ItemsFieldNumber = 4;
  private ItemList items_;

  [DebuggerNonUserCode]
  public static MessageParser<ModUnloadResponse> Parser => ModUnloadResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ModReflection.Descriptor.MessageTypes[3];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ModUnloadResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ModUnloadResponse()
  {
  }

  [DebuggerNonUserCode]
  public ModUnloadResponse(ModUnloadResponse other)
    : this()
  {
    this.carrierSeqID_ = other.carrierSeqID_;
    this.modInfos_ = other.modInfos_.Clone();
    this.groupID_ = other.groupID_;
    this.items_ = other.items_ != null ? other.items_.Clone() : (ItemList) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ModUnloadResponse Clone() => new ModUnloadResponse(this);

  [DebuggerNonUserCode]
  public int CarrierSeqID
  {
    get => this.carrierSeqID_;
    set => this.carrierSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<LoadModInfo> ModInfos => this.modInfos_;

  [DebuggerNonUserCode]
  public int GroupID
  {
    get => this.groupID_;
    set => this.groupID_ = value;
  }

  [DebuggerNonUserCode]
  public ItemList Items
  {
    get => this.items_;
    set => this.items_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ModUnloadResponse);

  [DebuggerNonUserCode]
  public bool Equals(ModUnloadResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CarrierSeqID == other.CarrierSeqID && this.modInfos_.Equals(other.modInfos_) && this.GroupID == other.GroupID && object.Equals((object) this.Items, (object) other.Items) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.CarrierSeqID != 0)
    {
      int num3 = num1;
      num2 = this.CarrierSeqID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.modInfos_.GetHashCode();
    if (this.GroupID != 0)
    {
      int num4 = hashCode1;
      num2 = this.GroupID;
      int hashCode2 = num2.GetHashCode();
      hashCode1 = num4 ^ hashCode2;
    }
    if (this.items_ != null)
      hashCode1 ^= this.Items.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.CarrierSeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CarrierSeqID);
    }
    this.modInfos_.WriteTo(output, ModUnloadResponse._repeated_modInfos_codec);
    if (this.GroupID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.GroupID);
    }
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
    if (this.CarrierSeqID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.CarrierSeqID);
    int size = num + this.modInfos_.CalculateSize(ModUnloadResponse._repeated_modInfos_codec);
    if (this.GroupID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.GroupID);
    if (this.items_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Items);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ModUnloadResponse other)
  {
    if (other == null)
      return;
    if (other.CarrierSeqID != 0)
      this.CarrierSeqID = other.CarrierSeqID;
    this.modInfos_.Add((IEnumerable<LoadModInfo>) other.modInfos_);
    if (other.GroupID != 0)
      this.GroupID = other.GroupID;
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
          this.CarrierSeqID = input.ReadInt32();
          continue;
        case 18:
          this.modInfos_.AddEntriesFrom(input, ModUnloadResponse._repeated_modInfos_codec);
          continue;
        case 24:
          this.GroupID = input.ReadInt32();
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
