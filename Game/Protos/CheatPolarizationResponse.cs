// Decompiled with JetBrains decompiler
// Type: Protos.CheatPolarizationResponse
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

public sealed class CheatPolarizationResponse : 
  IMessage<CheatPolarizationResponse>,
  IMessage,
  IEquatable<CheatPolarizationResponse>,
  IDeepCloneable<CheatPolarizationResponse>
{
  private static readonly MessageParser<CheatPolarizationResponse> _parser = new MessageParser<CheatPolarizationResponse>((Func<CheatPolarizationResponse>) (() => new CheatPolarizationResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ItemsFieldNumber = 1;
  private ItemList items_;
  public const int ModUnLoadInfosFieldNumber = 2;
  private static readonly FieldCodec<ModChangeInfo> _repeated_modUnLoadInfos_codec = FieldCodec.ForMessage<ModChangeInfo>(18U, ModChangeInfo.Parser);
  private readonly RepeatedField<ModChangeInfo> modUnLoadInfos_ = new RepeatedField<ModChangeInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<CheatPolarizationResponse> Parser
  {
    get => CheatPolarizationResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[37];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatPolarizationResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatPolarizationResponse()
  {
  }

  [DebuggerNonUserCode]
  public CheatPolarizationResponse(CheatPolarizationResponse other)
    : this()
  {
    this.items_ = other.items_ != null ? other.items_.Clone() : (ItemList) null;
    this.modUnLoadInfos_ = other.modUnLoadInfos_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatPolarizationResponse Clone() => new CheatPolarizationResponse(this);

  [DebuggerNonUserCode]
  public ItemList Items
  {
    get => this.items_;
    set => this.items_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<ModChangeInfo> ModUnLoadInfos => this.modUnLoadInfos_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatPolarizationResponse);

  [DebuggerNonUserCode]
  public bool Equals(CheatPolarizationResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Items, (object) other.Items) && this.modUnLoadInfos_.Equals(other.modUnLoadInfos_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.items_ != null)
      num ^= this.Items.GetHashCode();
    int hashCode = num ^ this.modUnLoadInfos_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.items_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.Items);
    }
    this.modUnLoadInfos_.WriteTo(output, CheatPolarizationResponse._repeated_modUnLoadInfos_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.items_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Items);
    int size = num + this.modUnLoadInfos_.CalculateSize(CheatPolarizationResponse._repeated_modUnLoadInfos_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatPolarizationResponse other)
  {
    if (other == null)
      return;
    if (other.items_ != null)
    {
      if (this.items_ == null)
        this.Items = new ItemList();
      this.Items.MergeFrom(other.Items);
    }
    this.modUnLoadInfos_.Add((IEnumerable<ModChangeInfo>) other.modUnLoadInfos_);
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
          if (this.items_ == null)
            this.Items = new ItemList();
          input.ReadMessage((IMessage) this.Items);
          continue;
        case 18:
          this.modUnLoadInfos_.AddEntriesFrom(input, CheatPolarizationResponse._repeated_modUnLoadInfos_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
