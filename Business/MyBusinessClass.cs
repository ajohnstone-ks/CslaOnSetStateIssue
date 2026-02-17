using Csla;
using Csla.Core;
using Csla.Serialization.Mobile;

namespace Business
{
    [Serializable]
    public class MyBusinessClass : BusinessBase<MyBusinessClass>
    {
	    public static readonly PropertyInfo<string> MyStringProperty = RegisterProperty<string>(nameof(MyString));
	    public string MyString
	    {
		    get => GetProperty(MyStringProperty);
		    set => SetProperty(MyStringProperty, value);
	    }

	    [Fetch]
	    private void Fetch()
	    {
		    using (BypassPropertyChecks)
		    {
			    MyString = "hello there";
		    }
	    }

	    protected override void OnSetState(SerializationInfo info, StateMode mode)
	    {
		    base.OnSetState(info, mode);

		    Console.WriteLine($"MyString from OnSetState = {MyString}");
	    }
    }
}
