# MAUI Android Bug: Rotated Border Position Incorrect on Initial Load

## Summary
When a `Border` element has both `Rotation` (90° or -90°) AND `HorizontalOptions="Start"` or `End` set **during initial load**, Android positions the element incorrectly. iOS positions it correctly.

## Root Cause
The bug only occurs when the rotated element is loaded with these properties from the start. If the element starts with `Rotation="0"` and is rotated later (via property change), it positions correctly on both platforms.

## Expected Behavior
- Badge should be positioned at the left edge of the screen, rotated -90°
- Badge's visual edge should touch the screen edge
- Should work identically on iOS and Android

## Actual Behavior on Android
- Badge is positioned incorrectly (partially off-screen or misaligned)
- The TranslationX property seems to be ignored or applied incorrectly
- The shadow appears in a different location than the badge itself

## Actual Behavior on iOS
- ✅ Works correctly

## To Reproduce

### Minimal Code (RotationBugPage.xaml)
```xaml
<Grid SafeAreaEdges="None">
    <Border x:Name="BadgeBox"
            BackgroundColor="White"
            StrokeThickness="1"
            Stroke="Gray"
            Padding="0"
            HorizontalOptions="Start"
            VerticalOptions="Center"
            Rotation="-90">
        <Border.Shadow>
            <Shadow Brush="Black" Opacity="0.4" Radius="16" Offset="0,8"/>
        </Border.Shadow>
        
        <VerticalStackLayout Spacing="8" HorizontalOptions="Center">
            <BoxView Color="Black"
                     HeightRequest="90"
                     WidthRequest="240"
                     HorizontalOptions="Center"/>
            <Label Text="Badge"
                   FontSize="12"
                   HorizontalTextAlignment="Center"/>
        </VerticalStackLayout>
    </Border>
</Grid>
```

### Steps
1. Create a modal ContentPage with the above XAML
2. Set `BackgroundColor="Transparent"` on the ContentPage
3. Push it modally: `await Navigation.PushModalAsync(page, false);`
4. **On Android**: Badge is positioned incorrectly
5. **On iOS**: Badge is positioned correctly

### Additional Notes
- Setting `TranslationX` directly on the Badge does NOT fix the issue on Android
- Calling `InvalidateMeasure()` does NOT fix the issue
- The bug does NOT occur if:
  - The Badge starts with `Rotation="0"` and is rotated later via property change
  - OR `HorizontalOptions="Center"` is used instead of "Start"/"End"

## Workaround
Start the element with `Rotation="0"`, wait for layout, then set the actual rotation:

```csharp
protected override async void OnAppearing()
{
    base.OnAppearing();
    
    // Badge starts with Rotation="0" in XAML
    await Task.Delay(100); // Wait for initial layout
    
    // Now set actual rotation
    BadgeBox.HorizontalOptions = LayoutOptions.Start;
    BadgeBox.Rotation = -90;
    
    // Calculate and apply TranslationX offset
    // ... position calculation code ...
}
```

## Environment
- .NET MAUI 10.0.20
- Android: Reproduces
- iOS: Works correctly
- Test Device: [Your Android device]

## Impact
This affects any UI that needs to display rotated elements at screen edges on initial load, such as:
- Rotated badges/cards at screen edges
- Vertical text labels at sides
- Rotated navigation elements

## Related
This appears to be a platform-specific layout calculation bug where Android's layout engine handles the combination of Rotation + LayoutOptions incorrectly during the initial measure/arrange pass.
