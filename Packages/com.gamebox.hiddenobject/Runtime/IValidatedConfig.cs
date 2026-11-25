namespace Gamebox.HiddenObject
{
    public interface IValidatedConfig
    {
        // Throws InvalidDataException naming the failing field; the loader adds the file name.
        void Validate();
    }
}
