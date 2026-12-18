namespace Presenter.ViewModels
{
    /// <summary>Элемент списка выбора с числовым значением и отображаемым названием.</summary>
    public sealed class ChoiceItem
    {
        public int Value { get; private set; }
        public string Text { get; private set; }

        public ChoiceItem(int value, string text)
        {
            Value = value;
            Text = text;
        }
    }
}
