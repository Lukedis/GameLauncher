using System;

namespace GameLauncher.Services;

public class PageFactory(Func<Type, ViewModelBase> factory)
{
   public T GetPageViewModel<T>(Action<T>? initializer = null) where T : ViewModelBase
   {
      var viewModel = (T)factory(typeof(T));
      
      initializer?.Invoke(viewModel);
      
      return viewModel;
   }
}