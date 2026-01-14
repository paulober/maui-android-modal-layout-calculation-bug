# MAUI Rotation Positioning Bug on Android

## Description

On Android, when an element in a **modal ContentPage with transparent background** has `HorizontalOptions="Start"` or `HorizontalOptions="End"` and is rotated 90° or -90°, it is **not positioned correctly** at the screen edge. The element appears offset from where it should be.

iOS positions rotated elements correctly.

## Steps to Reproduce

1. Create a modal `ContentPage` with `BackgroundColor="Transparent"`
2. Add overlapping Grids with `RowDefinitions="*"` and `ColumnDefinitions="*"`
3. Add a `Border` with `HorizontalOptions="Start"` and `VerticalOptions="Center"`
4. Set `Rotation="-90"` (or `90` for End)
5. Open page with `Navigation.PushModalAsync`
6. Run on Android

**Result**: Element is **not** touching the screen edge as expected

## Code Sample

```xml
<ContentPage BackgroundColor="Transparent">
    <Grid SafeAreaEdges="None" RowDefinitions="*" ColumnDefinitions="*">
        <Grid SafeAreaEdges="None" Grid.Row="0" Grid.Column="0">
            <BoxView BackgroundColor="Black" Opacity="0.7"/>
        </Grid>
        
        <Grid SafeAreaEdges="None" Grid.Row="0" Grid.Column="0">
            <Border BackgroundColor="Orange"
                    WidthRequest="200"
                    HeightRequest="100"
                    HorizontalOptions="Start"
                    VerticalOptions="Center"
                    Rotation="-90">
                <Label Text="Should touch LEFT edge"/>
            </Border>
        </Grid>
    </Grid>
</ContentPage>
```

**Expected**: Orange box's visual edge touches the left screen edge after rotation  
**Actual on Android**: Orange box is positioned incorrectly - appears partially off-screen or centered wrong  
**iOS**: Works correctly

## Interactive Demo

Run MauiApp2 and click buttons to test different positions:
- Top Left/Right: Work correctly (no rotation)
- **Center Left (-90°)**: Bug visible - wrong position
- **Center Right (90°)**: Bug visible - wrong position  
- Bottom Left/Right: May show issues with 180° rotation

## Root Cause

On Android, in modal pages with transparent backgrounds:
1. The layout positioning (`HorizontalOptions`, `VerticalOptions`) is applied **before** rotation
2. The element is positioned at the edge based on its **un-rotated** bounds
3. Then rotation is applied, causing the visual position to be incorrect
4. The rotation appears to happen in a different coordinate space than expected

On iOS, the layout system correctly accounts for rotation when positioning elements, even in modal transparent pages.

## Impact

Affects any UI that needs rotated elements positioned at screen edges:
- Rotated badges/labels at screen sides
- Vertical tabs or navigation elements
- Rotated headers/footers
- Any custom rotated layout element

## Workaround Attempts

None of the following work reliably on Android:

1. ❌ **TranslationX after rotation** - Translations apply in rotated coordinate space
2. ❌ **TranslationY for horizontal movement** - Axis mapping is inconsistent
3. ❌ **Using Margin** - Applied before rotation, same issue
4. ❌ **Center + Translation** - Calculation complex and unreliable

## Suggested Fix

MAUI should apply layout positioning (`HorizontalOptions`, `VerticalOptions`) **after** rotation is applied, or provide a way to specify render transform origin and order of operations for layout+rotation on Android to match iOS behavior.

## Environment

- .NET MAUI
- Android API 36 (tested)
- iOS works correctly
