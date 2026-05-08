using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.RegularExpressions;

namespace Rfc2047EncoderDecoder;

internal static partial class Rfc2047Helper
{
    internal static string EncodeOrDecode(string? input, EncodingConversion conversionMode, ILogger logger, CancellationToken cancellationToken)
    {
        string conversionResult
            = conversionMode switch
            {
                EncodingConversion.Encode
                    => EncodeRfc2047Data(
                        input,
                        logger,
                        cancellationToken),

                EncodingConversion.Decode
                    => DecodeRfc2047Data(
                        input,
                        logger,
                        cancellationToken),

                _ => throw new NotSupportedException(),
            };

        cancellationToken.ThrowIfCancellationRequested();

        return conversionResult;
    }

    internal static string EncodeRfc2047Data(string? data, ILogger logger, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(data))
        {
            return string.Empty;
        }

        string encoded = string.Empty;
        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            bool isAsciiOnly = data.All(static c => c <= 0x7F);
            if (isAsciiOnly)
            {
                encoded = data;
            }
            else
            {
                byte[] bytes = Encoding.UTF8.GetBytes(data);
                string base64 = Convert.ToBase64String(bytes);
                encoded = $"=?UTF-8?B?{base64}?=";
            }

            cancellationToken.ThrowIfCancellationRequested();
        }
        catch (OperationCanceledException)
        {
            // ignore;
        }
        catch (Exception ex)
        {
            LogFailEncodeRfc2047(logger, ex);
            return ex.Message;
        }

        return encoded;
    }

    internal static string DecodeRfc2047Data(string? data, ILogger logger, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(data))
        {
            return string.Empty;
        }

        string? decoded = string.Empty;

        try
        {
            const string pattern = @"=\?([^?]+)\?([bBqQ])\?([^?]+)\?=";

            decoded = Regex.Replace(data, pattern, match =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                string charset = match.Groups[1].Value;
                string mode = match.Groups[2].Value.ToUpperInvariant();
                string encodedPart = match.Groups[3].Value;
                Encoding encoding = Encoding.GetEncoding(charset);

                byte[] bytes;
                if (mode == "B")
                {
                    bytes = Convert.FromBase64String(encodedPart);
                }
                else
                {
                    string q = encodedPart.Replace('_', ' ');
                    using MemoryStream ms = new();

                    for (int i = 0; i < q.Length; i++)
                    {
                        cancellationToken.ThrowIfCancellationRequested();

                        if (q[i] == '=' && i + 2 < q.Length &&
                            IsHexChar(q[i + 1]) &&
                            IsHexChar(q[i + 2]))
                        {
                            ms.WriteByte(Convert.ToByte(q.Substring(i + 1, 2), 16));
                            i += 2;
                        }
                        else
                        {
                            ms.WriteByte((byte)q[i]);
                        }
                    }

                    bytes = ms.ToArray();
                }

                return encoding.GetString(bytes);
            });

            cancellationToken.ThrowIfCancellationRequested();
        }
        catch (Exception ex) when (ex is OperationCanceledException || ex is FormatException)
        {
            // ignore;
        }
        catch (Exception ex)
        {
            LogFailDecodeRfc2047(logger, ex);
            return ex.Message;
        }

        return decoded;

        static bool IsHexChar(char c)
            => (c >= '0' && c <= '9')
            || (c >= 'A' && c <= 'F')
            || (c >= 'a' && c <= 'f');
    }

    private static void LogFailEncodeRfc2047(ILogger logger, Exception exception)
    {
        logger.LogError(0, exception, $"Failed to encode text to RFC2047.");
    }

    private static void LogFailDecodeRfc2047(ILogger logger, Exception exception)
    {
        logger.LogError(1, exception, $"Failed to decode text from RFC2047.");
    }
}