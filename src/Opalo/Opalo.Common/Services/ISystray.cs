using Opalo.Models.Enums;
using System;

namespace Opalo.Common.Services
{
    public interface ISystray : IDisposable
    {
        void SetTheme(AppTheme theme);
        void ShowBalloonNotification(int timeout, string title, string msg);
        void Visibility(bool visible);
    }
}