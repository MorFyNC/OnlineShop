using MsBox.Avalonia;

namespace OnlineShop.Services
{
    public static class ErrorMessageService
    {
        public static void ShowMessage(string caption, string message)
        {
            var box = MessageBoxManager.GetMessageBoxStandard(caption, message, MsBox.Avalonia.Enums.ButtonEnum.Ok);
            box.ShowAsync();
        }
        public static void ShowError(string message)
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Внимание", message, MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error, Avalonia.Controls.WindowStartupLocation.CenterScreen);
            box.ShowAsync();
        }
    }
}
