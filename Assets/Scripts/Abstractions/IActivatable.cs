namespace Door_Button
{
    public interface IActivatable
    {
        void OnInputChanged(IInput input, bool active);
    }
}