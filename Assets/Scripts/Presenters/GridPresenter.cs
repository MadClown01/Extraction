using Models;
using Views;

namespace Presenters
{
	public class GridPresenter : AbstractPresenter<GridModel, GridView>
	{
		public GridPresenter(GridModel model, GridView view) : base(model, view)
		{
			View.Render(Model.Width, Model.Height);
		}
	}
}

