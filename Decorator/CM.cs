public class CM
{
    private bool _lock;
    private List<ICommand> _list = new List<ICommand>();
    private CM() { }

    private static CM _instance = null;

    public static CM Instance()
    {
        if(_instance == null)
            _instance = new CM();
        return _instance;
    }

    public void Registry(ICommand c)
    {
        if (_lock) 
            return;
        _list.Add(c);      
    }

    public void Undo()
    {
        if (_list.Count == 1)
            return;
        _lock = true;
        _list.RemoveAt(_list.Count - 1);
        foreach(ICommand c in _list)
            c.Execute();
        _lock = false;
    }
}
