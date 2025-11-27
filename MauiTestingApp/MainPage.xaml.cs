using System.Text.Json;

namespace MauiTestingApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnOpenFileClicked(object? sender, EventArgs e)
    {
        try
        {
            FileInfoLabel.Text = "picking file...";
            var result = await GetPickedFile();
            FileInfoLabel.Text = "Picked File, updating result...";
            FileInfoLabel.Text = result ?? "Null Result";
        }
        catch (Exception ex)
        {
            FileInfoLabel.Text = ex.Message;
        }
    }

    public async Task<string> GetPickedFile()
    {
        try
        {
            var result = await FilePicker.Default.PickAsync();
            var resString = JsonSerializer.Serialize(result);
            FileResultString.Text = resString;
            if (result == null)
            {
                return "File Result Null";
            }
            else
            {
                return $"File Name is {result.FileName}";
            }
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }

    private async void OnGeoLocationClicked(object? sender, EventArgs e)
    {
        var res = await GetCachedLocation();
        GeoLocationLabel.Text = res;
    }

    public async Task<string> GetCachedLocation()
    {
        try
        {
            Location location = await Geolocation.Default.GetLastKnownLocationAsync();

            if (location != null)
                return $"Latitude: {location.Latitude}, Longitude: {location.Longitude}, Altitude: {location.Altitude}";
        }
        catch (FeatureNotSupportedException fnsEx)
        {
            // Handle not supported on device exception
            return fnsEx.Message;
        }
        catch (FeatureNotEnabledException fneEx)
        {
            // Handle not enabled on device exception
            return fneEx.Message;
        }
        catch (PermissionException pEx)
        {
            // Handle permission exception
            return pEx.Message;
        }
        catch (Exception ex)
        {
            // Unable to get location
            return ex.Message;
        }

        return "None";
    }
}
