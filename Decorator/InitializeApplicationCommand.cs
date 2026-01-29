public class InitializeApplicationCommand : ACommand
{
    private Action _initializationAction;

    public InitializeApplicationCommand(Action initializationAction)
    {
        _initializationAction = initializationAction;
    }

    protected override void doExecute()
    {
        _initializationAction?.Invoke();
    }


}
