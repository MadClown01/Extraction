using Models;
using Views;

namespace Presenters
{
    public class GridPresenter
    {
        public readonly GridModel model;
        public readonly GridView view;
        public GridPresenter(GridModel model, GridView view)
        {
            this.model = model;
            this.view = view;

            view.Render(model.Width, model.Height);
        }
    }
}

