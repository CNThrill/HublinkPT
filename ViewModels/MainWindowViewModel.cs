using System.Collections.ObjectModel;
using Avalonia.Controls.ApplicationLifetimes;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HubLink.Helpers;
using HubLink.Models;
using HubLink.Services;

namespace HubLink.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IShipmentService _service;
    private readonly string _branchCode;
    private List<Shipment> _allShipments = new();
    private CancellationTokenSource? _cts;

    // ── Observable properties ──────────────────────────────────────────────

    [ObservableProperty] private ObservableCollection<Shipment> _displayedShipments = new();
    [ObservableProperty] private string _selectedStatus = "All";
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string _statusMessage = "Ready. Click Sync Data to retrieve shipments.";
    [ObservableProperty] private bool _hasError;
    [ObservableProperty] private string _lastSyncedLabel = string.Empty;

    // Summary counts
    [ObservableProperty] private int _totalCount;
    [ObservableProperty] private int _pendingCount;
    [ObservableProperty] private int _inTransitCount;
    [ObservableProperty] private int _deliveredCount;
    [ObservableProperty] private int _exceptionCount;

    public List<string> StatusOptions { get; } = new() { "All", "Pending", "InTransit", "Delivered", "Exception" };

    public MainWindowViewModel(IShipmentService service, string branchCode)
    {
        _service = service;
        _branchCode = branchCode;
    }

    // ── Sync command ───────────────────────────────────────────────────────

    [RelayCommand]
    private async Task SyncAsync()
    {
        if (IsLoading) return;

        _cts?.Cancel();
        _cts = new CancellationTokenSource();

        IsLoading = true;
        HasError = false;
        StatusMessage = $"Retrieving shipments for {_branchCode}…";

        try
        {
            var result = await _service.GetShipmentsAsync(_branchCode, _cts.Token);
            _allShipments = result.Shipments ?? new();
            ApplyFilter();
            UpdateSummary();
            LastSyncedLabel = $"Last synced: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
            StatusMessage = _allShipments.Count == 0
                ? $"No shipments found for branch {_branchCode}."
                : $"Loaded {_allShipments.Count} shipment(s) for {_branchCode}.";
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException || _cts?.IsCancellationRequested == false)
        {
            HasError = true;
            StatusMessage = "Request timed out. The service did not respond in time.";
        }
        catch (OperationCanceledException)
        {
            StatusMessage = "Sync cancelled.";
        }
        catch (HttpRequestException ex)
        {
            HasError = true;
            StatusMessage = $"Connection error: {ex.Message}";
        }
        catch (InvalidOperationException ex)
        {
            HasError = true;
            StatusMessage = $"Data error: {ex.Message}";
        }
        catch (Exception ex)
        {
            HasError = true;
            StatusMessage = $"Unexpected error: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    // ── Filter ─────────────────────────────────────────────────────────────

    partial void OnSelectedStatusChanged(string value) => ApplyFilter();

    private void ApplyFilter()
    {
        var filtered = SelectedStatus == "All"
            ? _allShipments
            : _allShipments.Where(s => s.Status == SelectedStatus).ToList();

        DisplayedShipments = new ObservableCollection<Shipment>(filtered);
    }

    // ── Summary ────────────────────────────────────────────────────────────

    private void UpdateSummary()
    {
        TotalCount     = _allShipments.Count;
        PendingCount   = _allShipments.Count(s => s.Status == "Pending");
        InTransitCount = _allShipments.Count(s => s.Status == "InTransit");
        DeliveredCount = _allShipments.Count(s => s.Status == "Delivered");
        ExceptionCount = _allShipments.Count(s => s.Status == "Exception");
    }

    // ── CSV Export ─────────────────────────────────────────────────────────

    [RelayCommand]
    private async Task ExportCsvAsync()
    {
        if (!DisplayedShipments.Any())
        {
            StatusMessage = "No records to export under the current filter.";
            return;
        }

        var window = Avalonia.Application.Current?.ApplicationLifetime is
            IClassicDesktopStyleApplicationLifetime dt ? dt.MainWindow : null;

        if (window is null) return;

        var dialog = new Avalonia.Platform.Storage.FilePickerSaveOptions
        {
            Title = "Save Shipment Export",
            SuggestedFileName = $"HubLink_Export_{_branchCode}_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
            FileTypeChoices = new[]
            {
                new Avalonia.Platform.Storage.FilePickerFileType("CSV File") { Patterns = new[] { "*.csv" } }
            }
        };

        var file = await window.StorageProvider.SaveFilePickerAsync(dialog);
        if (file is null) return;

        try
        {
            var path = file.Path.LocalPath;
            CsvExporter.Export(DisplayedShipments, path);
            StatusMessage = $"Exported {DisplayedShipments.Count} record(s) to: {System.IO.Path.GetFileName(path)}";
            HasError = false;
        }
        catch (Exception ex)
        {
            HasError = true;
            StatusMessage = $"Export failed: {ex.Message}";
        }
    }
}
