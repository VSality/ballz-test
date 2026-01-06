
namespace Game.Infrastructure.UI
{
    public interface IUiPresenterFactory
    {
        BaseWindowPresenter CreatePresenter<TPresenter>()
            where TPresenter : BaseWindowPresenter;
    }

}
