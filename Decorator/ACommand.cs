public abstract class ACommand : ICommand
{

    public void Execute()
    {
        CM.Instance().Registry(this);
        this.doExecute();
    }

    protected abstract void doExecute();
}
