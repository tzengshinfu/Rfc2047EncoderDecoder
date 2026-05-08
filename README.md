# RFC 2047 Encoder / Decoder for DevToys

An extension tool for [DevToys](https://devtoys.app/) that converts text to and from RFC 2047 encoded-word format.

RFC 2047 is commonly used in email headers for non-ASCII text, for example:

- Encoded word: `=?UTF-8?B?57mB6auU5Lit5Y2c?=`
- Decoded text: `繁體中文`

## Features

- Encode plain text into RFC 2047 encoded-word format.
- Decode RFC 2047 encoded words back to readable text.
- Toggle between Encode and Decode modes in the DevToys UI.
- Live conversion while typing.

## Current Behavior

This project currently implements the following logic:

- Encoding:
  - If the input is ASCII-only, the text is returned unchanged.
  - If the input contains non-ASCII characters, the tool encodes the full input as UTF-8 Base64 and wraps it as one encoded word:
    - `=?UTF-8?B?<base64>?=`
- Decoding:
  - Supports both `B` (Base64) and `Q` (Quoted-Printable-like) RFC 2047 modes.
  - Uses the charset declared in each encoded word and decodes via .NET encodings.
  - Decodes all matches in the input that follow the encoded-word pattern.

## Requirements

- .NET 10 SDK
- DevToys (version that supports external extensions)

## Build

From the repository root:

```bash
dotnet restore
dotnet build Rfc2047EncoderDecoder.slnx
```

To create a NuGet package:

```bash
dotnet pack Rfc2047EncoderDecoder/Rfc2047EncoderDecoder.csproj -c Release
```

## Install in DevToys

1. Build and pack the extension or
   download the `Rfc2047EncoderDecoder` NuGet package from [NuGet.org](https://www.nuget.org/packages/Rfc2047EncoderDecoder).
2. Open DevToys.
3. Go to **Manage extensions**.
4. Click **Install an extension** and select the produced package.

If you install manually by extracting a package, place it in the DevToys plugin folder:

- Windows: `%LocalAppData%/DevToys/Plugins/`
- macOS: `~/Library/com.devtoys/Plugins/`
- Linux: `~/.local/share/devtoys/Plugins/`

## Usage

1. Open DevToys and select **RFC 2047 Encoder / Decoder**.
2. Choose conversion mode:
  - **Encode**: text -> RFC 2047 encoded words
  - **Decode**: RFC 2047 encoded words -> text
3. Enter input in the **Input** panel.
4. Read the result in the **Output** panel.

## Project Structure

- `Rfc2047EncoderDecoder/Rfc2047EncoderDecoderGui.cs`: DevToys GUI tool definition and interaction flow.
- `Rfc2047EncoderDecoder/Rfc2047Helper.cs`: RFC 2047 encode/decode implementation.
- `Rfc2047EncoderDecoder/EncodingConversion.cs`: conversion mode enum.
- `Rfc2047EncoderDecoder/Rfc2047EncoderDecoder.resx`: localizable UI strings.

## Notes and Limitations

- The encoder currently outputs a single UTF-8 Base64 encoded word for non-ASCII input.
- The tool does not currently split long encoded output into multiple encoded words.
- `GetFontDefinitionsAsync()` in `Rfc2047EncoderDecoderResourceAssemblyIdentifier` is not implemented yet.
