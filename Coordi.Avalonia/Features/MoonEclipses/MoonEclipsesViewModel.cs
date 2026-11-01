using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Compute.Core.Domain.Entities.Models;
using Compute.Core.Domain.Entities.Models.Eclipses;
using Compute.Core.Domain.Services.Moon;
using Coordi.Shared.Helpers;
using Coordi.Shared.ViewModels;

namespace Coordi.Features.MoonEclipses;

public partial class MoonEclipsesViewModel : BaseViewModel, ICompute
{
    private readonly IMoonService _moonService;

    [ObservableProperty]
    private ObservableCollection<LunarEclipseInfo> _eclipses = [];

    [ObservableProperty]
    private bool _showOnlyVisible;

    public MoonEclipsesViewModel(ViewModelServices services, IMoonService moonService)
        : base(services)
    {
        _moonService = moonService;
        _showOnlyVisible = Coordi.Shared.Helpers.Settings.ShowOnlyVisibleEclipses;
    }

    [RelayCommand]
    private void ToggleFilter()
    {
        ShowOnlyVisible = !ShowOnlyVisible;
        Coordi.Shared.Helpers.Settings.ShowOnlyVisibleEclipses = ShowOnlyVisible;
        if (_selection.SelectedLocation != null)
        {
            _ = GetData(_selection.SelectedLocation);
        }
    }

    protected override async Task GetData(Location location)
    {
        IsBusy = true;
        try
        {
            var all = await _moonService.GetMoonEclipsesAsync(location, DateTime.Today);
            var filtered = ShowOnlyVisible ? all.Where(e => e.IsVisible).ToList() : all;

            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                Eclipses.Clear();
                foreach (var item in filtered)
                {
                    Eclipses.Add(item);
                }
            });
        }
        finally
        {
            IsBusy = false;
        }
    }
}
