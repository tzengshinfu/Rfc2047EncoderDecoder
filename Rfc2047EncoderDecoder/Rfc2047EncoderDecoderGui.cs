using DevToys.Api;
using Microsoft.Extensions.Logging;
using System.ComponentModel.Composition;
using static DevToys.Api.GUI;

namespace Rfc2047EncoderDecoder;

[Export(typeof(IGuiTool))]
[Name("Rfc2047EncoderDecoder")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '\uf5ed',
    GroupName = PredefinedCommonToolGroupNames.EncodersDecoders,
    ResourceManagerAssemblyIdentifier = nameof(Rfc2047EncoderDecoderResourceAssemblyIdentifier),
    ResourceManagerBaseName = "Rfc2047EncoderDecoder.Rfc2047EncoderDecoder",
    ShortDisplayTitleResourceName = nameof(Rfc2047EncoderDecoder.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(Rfc2047EncoderDecoder.LongDisplayTitle),
    DescriptionResourceName = nameof(Rfc2047EncoderDecoder.Description),
    AccessibleNameResourceName = nameof(Rfc2047EncoderDecoder.AccessibleName))]
internal sealed class Rfc2047EncoderDecoderGui : IGuiTool, IDisposable
{
    private static readonly SettingDefinition<EncodingConversion> conversionMode
        = new(
            name: $"{nameof(Rfc2047EncoderDecoderGui)}.{nameof(conversionMode)}",
            defaultValue: EncodingConversion.Encode);

    private enum GridRows
    {
        Settings,
        Input,
        Output
    }

    private enum GridColumns
    {
        Stretch
    }

    private readonly DisposableSemaphore _semaphore = new();
    private readonly ILogger _logger;
    private readonly ISettingsProvider _settingsProvider;
    private readonly IUISwitch _conversionModeSwitch = Switch("html-conversion-mode-switch");
    private readonly IUIMultiLineTextInput _inputText = MultiLineTextInput("html-input-box");
    private readonly IUIMultiLineTextInput _outputText = MultiLineTextInput("html-output-box");

    private CancellationTokenSource? _cancellationTokenSource;

    [ImportingConstructor]
    public Rfc2047EncoderDecoderGui(ISettingsProvider settingsProvider)
    {
        _logger = this.Log();
        _settingsProvider = settingsProvider;

        switch (_settingsProvider.GetSetting(conversionMode))
        {
            case EncodingConversion.Encode:
                _conversionModeSwitch.On();
                _inputText.AutoWrap();
                _outputText.AlwaysWrap();
                break;

            case EncodingConversion.Decode:
                _inputText.AlwaysWrap();
                _outputText.AutoWrap();
                break;

            default:
                throw new NotSupportedException();
        }
    }

    // For unit tests.
    internal Task? WorkTask { get; private set; }

    public UIToolView View
        => new(
            isScrollable: true,
            Grid()
                .RowLargeSpacing()

                .Rows(
                    (GridRows.Settings, Auto),
                    (GridRows.Input, new UIGridLength(1, UIGridUnitType.Fraction)),
                    (GridRows.Output, new UIGridLength(1, UIGridUnitType.Fraction)))

                .Columns(
                    (GridColumns.Stretch, new UIGridLength(1, UIGridUnitType.Fraction)))

                .Cells(
                    Cell(
                        GridRows.Settings,
                        GridColumns.Stretch,

                        Stack()
                            .Vertical()
                            .SmallSpacing()

                            .WithChildren(
                                Label()
                                    .Text(Rfc2047EncoderDecoder.ConfigurationTitle),

                                Setting("html-conversion-mode-setting")
                                    .Icon("FluentSystemIcons", '\uF18D')
                                    .Title(Rfc2047EncoderDecoder.ConversionTitle)
                                    .Description(Rfc2047EncoderDecoder.ConversionDescription)

                                    .InteractiveElement(
                                        _conversionModeSwitch
                                            .OnText(Rfc2047EncoderDecoder.ConversionEncode)
                                            .OffText(Rfc2047EncoderDecoder.ConversionDecode)
                                            .OnToggle(OnConversionModeChanged)))),

                    Cell(
                        GridRows.Input,
                        GridColumns.Stretch,

                        _inputText
                            .Title(Rfc2047EncoderDecoder.InputTitle)
                            .OnTextChanged(OnInputTextChanged)),

                    Cell(
                        GridRows.Output,
                        GridColumns.Stretch,

                        _outputText
                            .Title(Rfc2047EncoderDecoder.OutputTitle)
                            .ReadOnly()
                            .Extendable())));

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
        throw new NotImplementedException();
    }

    public void Dispose()
    {
        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource?.Dispose();
        _semaphore.Dispose();
    }

    private void OnConversionModeChanged(bool conversionMode)
    {
        _settingsProvider.SetSetting(Rfc2047EncoderDecoderGui.conversionMode, conversionMode ? EncodingConversion.Encode : EncodingConversion.Decode);
        _inputText.Text(_outputText.Text); // This will trigger a conversion.
    }

    private void OnInputTextChanged(string text)
    {
        StartConvert(text);
    }

    private void StartConvert(string text)
    {
        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource?.Dispose();
        _cancellationTokenSource = new CancellationTokenSource();

        WorkTask = ConvertAsync(text, _settingsProvider.GetSetting(conversionMode), _cancellationTokenSource.Token);
    }

    private async Task ConvertAsync(string input, EncodingConversion conversionModeSetting, CancellationToken cancellationToken)
    {
        using (await _semaphore.WaitAsync(cancellationToken))
        {
            await TaskSchedulerAwaiter.SwitchOffMainThreadAsync(cancellationToken);

            _outputText.Text(
                Rfc2047Helper.EncodeOrDecode(
                    input,
                    conversionModeSetting,
                    _logger,
                    cancellationToken));
        }
    }
}