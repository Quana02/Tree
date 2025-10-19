namespace Tree.Pages.Shared
{
    public class TagSelectorModel
    {
        public string Id { get; set; } = "";
        public string Label { get; set; } = "";
        public string InputName { get; set; } = "";
        public string ValueField { get; set; } = "Id";
        public string TextField { get; set; } = "Name";
        public bool AutoOpen { get; set; } = false;
        public List<object> Items { get; set; } = new();
        public List<int> SelectedIds { get; set; } = new();
    }
}
