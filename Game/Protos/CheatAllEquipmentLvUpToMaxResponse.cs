// Decompiled with JetBrains decompiler
// Type: Protos.CheatAllEquipmentLvUpToMaxResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CheatAllEquipmentLvUpToMaxResponse : 
  IMessage<CheatAllEquipmentLvUpToMaxResponse>,
  IMessage,
  IEquatable<CheatAllEquipmentLvUpToMaxResponse>,
  IDeepCloneable<CheatAllEquipmentLvUpToMaxResponse>
{
  private static readonly MessageParser<CheatAllEquipmentLvUpToMaxResponse> _parser = new MessageParser<CheatAllEquipmentLvUpToMaxResponse>((Func<CheatAllEquipmentLvUpToMaxResponse>) (() => new CheatAllEquipmentLvUpToMaxResponse()));
  private UnknownFieldSet _unknownFields;
  public const int UpdateInfoFieldNumber = 1;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<CheatAllEquipmentLvUpToMaxResponse> Parser
  {
    get => CheatAllEquipmentLvUpToMaxResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[27];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatAllEquipmentLvUpToMaxResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatAllEquipmentLvUpToMaxResponse()
  {
  }

  [DebuggerNonUserCode]
  public CheatAllEquipmentLvUpToMaxResponse(CheatAllEquipmentLvUpToMaxResponse other)
    : this()
  {
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatAllEquipmentLvUpToMaxResponse Clone() => new CheatAllEquipmentLvUpToMaxResponse(this);

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as CheatAllEquipmentLvUpToMaxResponse);
  }

  [DebuggerNonUserCode]
  public bool Equals(CheatAllEquipmentLvUpToMaxResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatAllEquipmentLvUpToMaxResponse other)
  {
    if (other == null)
      return;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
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
        if (this.updateInfo_ == null)
          this.UpdateInfo = new UpdateInfo();
        input.ReadMessage((IMessage) this.UpdateInfo);
      }
    }
  }
}
