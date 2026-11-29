using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AvaloniaGUI;


public class MainViewModel : INotifyPropertyChanged
{
    private static void Main(string[] args)
    {
        //Currently Blank
    }
    private string _title = "Regulatory Compliance Tool";
    private string _selectedFile = "No file selected";
    private string _userRequest = string.Empty;
    private string _status = "Waiting for drawing";

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Title
    {
        get
        {
            return _title;
        }

        set
        {
            SetProperty(ref _title, value);
        }
    }

    public string SelectedFile
    {
        get
        {
            return _selectedFile;
        }

        set
        {
            SetProperty(ref _selectedFile, value);
        }
    }

    public string UserRequest
    {
        get
        {
            return _userRequest;
        }

        set
        {
            SetProperty(ref _userRequest, value);
        }
    }

    public string Status
    {
        get
        {
            return _status;
        }

        set
        {
            SetProperty(ref _status, value);
        }
    }

    private bool SetProperty<T>(
        ref T field,
        T value,
        [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));

        return true;
    }
}
