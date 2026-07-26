public abstract class AbstractPresenter<TModel, TView>
{
	protected TModel Model { get; }
	protected TView View { get; }
	protected AbstractPresenter(TModel model, TView view)
	{
		Model = model;
		View = view;
	}
}
