namespace ModifiedBlazorComponentsLibrary.Services
{
    public class SharedFunctions
    {
        public int? BoolToInt(bool value) { return value ? 1 : 0; }
        public bool IntToBool(int? value) { return value == 1 ? true : false; }
        public string BoolToString(bool value) { return value ? "Y" : "N"; }
        public bool StringToBool(string? value) { return value == "Y" ? true : false; }
    }
}
