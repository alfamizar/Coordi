using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Coordi.Shared.Helpers;
using Coordi.Shared.ViewModels;
using OpticsCalc = Compute.Core.Utils.Optics;

namespace Coordi.Features.Optics;

public partial class OpticsViewModel : BaseViewModel
{
    [ObservableProperty]
    private double _focalLengthMm = 50.0;

    [ObservableProperty]
    private double _aperture = 2.8;

    [ObservableProperty]
    private double _subjectDistanceMeters = 5.0;

    [ObservableProperty]
    private string _hyperfocalText = string.Empty;

    [ObservableProperty]
    private string _nearLimitText = string.Empty;

    [ObservableProperty]
    private string _farLimitText = string.Empty;

    [ObservableProperty]
    private string _fovHorizontalText = string.Empty;

    [ObservableProperty]
    private string _fovVerticalText = string.Empty;

    [ObservableProperty]
    private string _rule500Text = string.Empty;

    [ObservableProperty]
    private string _ruleNpfText = string.Empty;

    public OpticsViewModel(ViewModelServices services) : base(services)
    {
        Calculate();
    }

    [RelayCommand]
    public void Calculate()
    {
        var sensor = OpticsCalc.SensorFormat.FullFrame;

        var dof = OpticsCalc.CalculateDepthOfField(FocalLengthMm, Aperture, SubjectDistanceMeters, sensor);
        HyperfocalText = $"{dof.HyperfocalMeters:F2} m";
        NearLimitText = $"{dof.NearLimitMeters:F2} m";
        FarLimitText = dof.FarLimitMeters is null ? "∞" : $"{dof.FarLimitMeters.Value:F2} m";

        var fov = OpticsCalc.CalculateFieldOfView(FocalLengthMm, SubjectDistanceMeters, sensor);
        FovHorizontalText = $"{fov.HorizontalDeg:F1}°";
        FovVerticalText = $"{fov.VerticalDeg:F1}°";

        var star = OpticsCalc.CalculateStarExposure(FocalLengthMm, Aperture, sensor, 6000, 0.0);
        Rule500Text = $"{star.Rule500Seconds:F1} s";
        RuleNpfText = $"{star.NpfSeconds:F1} s";
    }
}
