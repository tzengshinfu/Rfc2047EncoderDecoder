namespace Rfc2047EncoderDecoder;

using System;

internal class Rfc2047EncoderDecoder
{

    private static global::System.Resources.ResourceManager resourceMan;

    private static global::System.Globalization.CultureInfo resourceCulture;

    [global::System.Diagnostics.CodeAnalysis.SuppressMessageAttribute("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
    internal Rfc2047EncoderDecoder()
    {
    }

    /// <summary>
    ///   Returns the cached ResourceManager instance used by this class.
    /// </summary>
    [global::System.ComponentModel.EditorBrowsableAttribute(global::System.ComponentModel.EditorBrowsableState.Advanced)]
    internal static global::System.Resources.ResourceManager ResourceManager
    {
        get
        {
            if (object.ReferenceEquals(resourceMan, null))
            {
                global::System.Resources.ResourceManager temp = new global::System.Resources.ResourceManager("Rfc2047EncoderDecoder.Rfc2047EncoderDecoder", typeof(Rfc2047EncoderDecoder).Assembly);
                resourceMan = temp;
            }
            return resourceMan;
        }
    }

    /// <summary>
    ///   Overrides the current thread's CurrentUICulture property for all
    ///   resource lookups using this strongly typed resource class.
    /// </summary>
    [global::System.ComponentModel.EditorBrowsableAttribute(global::System.ComponentModel.EditorBrowsableState.Advanced)]
    internal static global::System.Globalization.CultureInfo Culture
    {
        get
        {
            return resourceCulture;
        }
        set
        {
            resourceCulture = value;
        }
    }

    /// <summary>
    ///   Looks up a localized string similar to A &quot;Hello World&quot; extension for DevToys.
    /// </summary>
    internal static string AccessibleName
    {
        get
        {
            return ResourceManager.GetString("AccessibleName", resourceCulture);
        }
    }

    /// <summary>
    ///   Looks up a localized string similar to A sample extension.
    /// </summary>
    internal static string Description
    {
        get
        {
            return ResourceManager.GetString("Description", resourceCulture);
        }
    }

    /// <summary>
    ///   Looks up a localized string similar to Hello World!.
    /// </summary>
    internal static string HelloWorldLabel
    {
        get
        {
            return ResourceManager.GetString("HelloWorldLabel", resourceCulture);
        }
    }

    /// <summary>
    ///   Looks up a localized string similar to My Awesome Extension.
    /// </summary>
    internal static string LongDisplayTitle
    {
        get
        {
            return ResourceManager.GetString("LongDisplayTitle", resourceCulture);
        }
    }

    /// <summary>
    ///   Looks up a localized string similar to My Extension.
    /// </summary>
    internal static string ShortDisplayTitle
    {
        get
        {
            return ResourceManager.GetString("ShortDisplayTitle", resourceCulture);
        }
    }

    /// <summary>
    ///   Looks up a localized string similar to Configuration.
    /// </summary>
    internal static string ConfigurationTitle
    {
        get
        {
            return ResourceManager.GetString("ConfigurationTitle", resourceCulture);
        }
    }

    /// <summary>
    ///   Looks up a localized string similar to Decode.
    /// </summary>
    internal static string ConversionDecode
    {
        get
        {
            return ResourceManager.GetString("ConversionDecode", resourceCulture);
        }
    }

    /// <summary>
    ///   Looks up a localized string similar to Select which conversion mode you want to use.
    /// </summary>
    internal static string ConversionDescription
    {
        get
        {
            return ResourceManager.GetString("ConversionDescription", resourceCulture);
        }
    }

    /// <summary>
    ///   Looks up a localized string similar to Encode.
    /// </summary>
    internal static string ConversionEncode
    {
        get
        {
            return ResourceManager.GetString("ConversionEncode", resourceCulture);
        }
    }

    /// <summary>
    ///   Looks up a localized string similar to Whether to encode or decode HTML.
    /// </summary>
    internal static string ConversionOptionDescription
    {
        get
        {
            return ResourceManager.GetString("ConversionOptionDescription", resourceCulture);
        }
    }

    /// <summary>
    ///   Looks up a localized string similar to Conversion.
    /// </summary>
    internal static string ConversionTitle
    {
        get
        {
            return ResourceManager.GetString("ConversionTitle", resourceCulture);
        }
    }

    /// <summary>
    ///   Looks up a localized string similar to Input.
    /// </summary>
    internal static string InputTitle
    {
        get
        {
            return ResourceManager.GetString("InputTitle", resourceCulture);
        }
    }

    /// <summary>
    ///   Looks up a localized string similar to Output.
    /// </summary>
    internal static string OutputTitle
    {
        get
        {
            return ResourceManager.GetString("OutputTitle", resourceCulture);
        }
    }
}