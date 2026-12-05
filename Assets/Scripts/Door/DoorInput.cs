namespace Door_Button
{
    public sealed class DoorInput : BaseInput, IActivatable
    {
        public void OnInputChanged(IInput input, bool active)
        {
            SetActive(active);
        }
    }
}
