// Decompiled with JetBrains decompiler
// Type: Protos.CS_SwitchChara
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CS_SwitchChara : 
  IMessage<CS_SwitchChara>,
  IMessage,
  IEquatable<CS_SwitchChara>,
  IDeepCloneable<CS_SwitchChara>
{
  private static readonly MessageParser<CS_SwitchChara> _parser = new MessageParser<CS_SwitchChara>((Func<CS_SwitchChara>) (() => new CS_SwitchChara()));
  private UnknownFieldSet _unknownFields;
  public const int PlayerIdFieldNumber = 1;
  private string playerId_ = "";
  public const int CharacterIdFieldNumber = 2;
  private int characterId_;

  [DebuggerNonUserCode]
  public static MessageParser<CS_SwitchChara> Parser => CS_SwitchChara._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[62];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CS_SwitchChara.Descriptor;
  }

  [DebuggerNonUserCode]
  public CS_SwitchChara()
  {
  }

  [DebuggerNonUserCode]
  public CS_SwitchChara(CS_SwitchChara other)
    : this()
  {
    this.playerId_ = other.playerId_;
    this.characterId_ = other.characterId_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CS_SwitchChara Clone() => new CS_SwitchChara(this);

  [DebuggerNonUserCode]
  public string PlayerId
  {
    get => this.playerId_;
    set => this.playerId_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int CharacterId
  {
    get => this.characterId_;
    set => this.characterId_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CS_SwitchChara);

  [DebuggerNonUserCode]
  public bool Equals(CS_SwitchChara other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.PlayerId != other.PlayerId) && this.CharacterId == other.CharacterId && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.PlayerId.Length != 0)
      hashCode ^= this.PlayerId.GetHashCode();
    if (this.CharacterId != 0)
      hashCode ^= this.CharacterId.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.PlayerId.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.PlayerId);
    }
    if (this.CharacterId != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.CharacterId);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.PlayerId.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.PlayerId);
    if (this.CharacterId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CharacterId);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CS_SwitchChara other)
  {
    if (other == null)
      return;
    if (other.PlayerId.Length != 0)
      this.PlayerId = other.PlayerId;
    if (other.CharacterId != 0)
      this.CharacterId = other.CharacterId;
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
          this.PlayerId = input.ReadString();
          continue;
        case 16 /*0x10*/:
          this.CharacterId = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
