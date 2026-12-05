namespace Cr.Maui.Controls;

public abstract partial class LineWrapper : ContentView
{
    public static readonly BindableProperty StartLineProperty =
        BindableProperty.Create(
            propertyName: nameof(StartLine),
            returnType: typeof(IView),
            declaringType: typeof(LineWrapper),
            propertyChanged: ReplaceStartLine);

    public static readonly BindableProperty EndLineProperty =
        BindableProperty.Create(
            propertyName: nameof(EndLine),
            returnType: typeof(IView),
            declaringType: typeof(LineWrapper),
            propertyChanged: ReplaceEndLine);

    private readonly Grid _grid;
    private readonly bool _isVerticalOrientation;

    protected LineWrapper(bool isVerticalOrientation)
    {
        _isVerticalOrientation = isVerticalOrientation;
        _grid = CreateGrid();
        ControlTemplate = new(CreateGridTemplate);
    }

    public IView? StartLine
    {
        get => (IView?)GetValue(StartLineProperty);
        set => SetValue(StartLineProperty, value);
    }

    public IView? EndLine
    {
        get => (IView?)GetValue(EndLineProperty);
        set => SetValue(EndLineProperty, value);
    }

    private static void ReplaceStartLine(BindableObject bindable, object oldValue, object newValue)
    {
        ((LineWrapper)bindable).ReplaceLine((IView?)oldValue, (IView?)newValue, index: 0);
    }

    private static void ReplaceEndLine(BindableObject bindable, object oldValue, object newValue)
    {
        ((LineWrapper)bindable).ReplaceLine((IView?)oldValue, (IView?)newValue, index: 2);
    }

    private Grid CreateGridTemplate()
    {
        AddViewToGrid(_grid, new ContentPresenter(), index: 1);

        return _grid;
    }

    private Grid CreateGrid()
    {
        return new Grid
        {
            ColumnDefinitions = _isVerticalOrientation
                ? [new(GridLength.Auto), new(GridLength.Star), new(GridLength.Auto)]
                : [new(GridLength.Star)],

            RowDefinitions = _isVerticalOrientation
                ? [new(GridLength.Star)]
                : [new(GridLength.Auto), new(GridLength.Star), new(GridLength.Auto)]
        };
    }

    private void AddViewToGrid(Grid grid, IView? view, int index)
    {
        if (view is null)
            return;

        if (_isVerticalOrientation)
            grid.Add(view, column: index, row: 0);
        else
            grid.Add(view, column: 0, row: index);
    }

    private void ReplaceLine(IView? oldLine, IView? newLine, int index)
    {
        if (oldLine is not null)
            _grid.Remove(oldLine);

        AddViewToGrid(_grid, newLine, index);
    }
}