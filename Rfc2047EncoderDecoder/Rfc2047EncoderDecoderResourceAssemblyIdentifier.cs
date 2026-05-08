using DevToys.Api;
using System.ComponentModel.Composition;

namespace Rfc2047EncoderDecoder;

[Export(typeof(IResourceAssemblyIdentifier))]
[Name(nameof(Rfc2047EncoderDecoderResourceAssemblyIdentifier))]
internal sealed class Rfc2047EncoderDecoderResourceAssemblyIdentifier : IResourceAssemblyIdentifier
{
    public ValueTask<FontDefinition[]> GetFontDefinitionsAsync()
    {
        throw new NotImplementedException();
    }
}