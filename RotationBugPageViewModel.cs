using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiApp2;

public class RotationBugPageViewModel : INotifyPropertyChanged
{
    private LayoutOptions _horizontalOptions = LayoutOptions.Center;
    private LayoutOptions _verticalOptions = LayoutOptions.Center;
    private double _rotation = 0;
    private double _translationX = 0;
    private double _translationY = 0;

    public LayoutOptions HorizontalOptions
    {
        get => _horizontalOptions;
        set
        {
            if (_horizontalOptions != value)
            {
                _horizontalOptions = value;
                OnPropertyChanged();
            }
        }
    }

    public LayoutOptions VerticalOptions
    {
        get => _verticalOptions;
        set
        {
            if (_verticalOptions != value)
            {
                _verticalOptions = value;
                OnPropertyChanged();
            }
        }
    }

    public double Rotation
    {
        get => _rotation;
        set
        {
            if (Math.Abs(_rotation - value) > 0.01)
            {
                _rotation = value;
                OnPropertyChanged();
            }
        }
    }

    public double TranslationX
    {
        get => _translationX;
        set
        {
            if (Math.Abs(_translationX - value) > 0.01)
            {
                _translationX = value;
                OnPropertyChanged();
            }
        }
    }

    public double TranslationY
    {
        get => _translationY;
        set
        {
            if (Math.Abs(_translationY - value) > 0.01)
            {
                _translationY = value;
                OnPropertyChanged();
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
