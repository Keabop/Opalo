using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Opalo.Common;
using Opalo.Common.Factories;
using Opalo.Common.Helpers.Shell;
using Opalo.Common.Helpers.Storage;
using Opalo.Common.Services;
using Opalo.Grpc.Client;
using Opalo.Models;
using Opalo.Models.Enums;
using Opalo.UI.Shared.Factories;
using Opalo.UI.Shared.Helpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Opalo.UI.Shared.ViewModels
{
    public partial class SettingsWallpaperViewModel : ObservableObject
    {
        private readonly IUserSettingsClient userSettings;
        private readonly IDesktopCoreClient desktopCore;
        private readonly IDialogService dialogService;
        private readonly IDispatcherService dispatcher;
        private readonly IDownloadService downloader;
        private readonly IResourceService i18n;
        private readonly IAudioDeviceFactory audioDeviceFactory;
        private readonly IApplicationsRulesFactory appRuleFactory;
        private readonly ICommandsClient commandsClient;

        public SettingsWallpaperViewModel(IUserSettingsClient userSettings,
            IDesktopCoreClient desktopCore,
            IDialogService dialogService,
            IDispatcherService dispatcher,
            ICommandsClient commandsClient,
            IDownloadService downloader,
            IResourceService i18n,
            IAudioDeviceFactory audioDeviceFactory,
            IApplicationsRulesFactory appRuleFactory)
        {
            this.i18n = i18n;
            this.userSettings = userSettings;
            this.desktopCore = desktopCore;
            this.dialogService = dialogService;
            this.appRuleFactory = appRuleFactory;
            this.commandsClient = commandsClient;
            this.audioDeviceFactory = audioDeviceFactory;
            this.dispatcher = dispatcher;
            this.downloader = downloader;

            AppMusicExclusionRules = new ObservableCollection<AppMusicExclusionRuleModel>(GetAppMusicExclusionRule());
            IsDesktopAutoWallpaper = userSettings.Settings.DesktopAutoWallpaper;
            IsLockScreenAutoWallpaper = userSettings.Settings.LockScreenAutoWallpaper;
            SelectedLockScreenBlendModeIndex = (int)userSettings.Settings.LockScreenBlendMode;
            SelectedWallpaperScalingIndex = (int)userSettings.Settings.WallpaperScaling;
            SelectedWallpaperInputMode = (int)userSettings.Settings.InputForward;
            MouseMoveOnDesktop = userSettings.Settings.MouseInputMovAlways;
            SelectedVideoPlayerIndex = (int)userSettings.Settings.VideoPlayer;
            VideoPlayerHWDecode = userSettings.Settings.VideoPlayerHwAccel;
            IsWindowsManageVideoColor = userSettings.Settings.VideoTargetColorSpaceMode == TargetColorspaceHintMode.source;
            SelectedGifPlayerIndex = (int)userSettings.Settings.GifPlayer;
            SelectedWebBrowserIndex = (int)userSettings.Settings.WebBrowser;
            WebDebuggingPort = userSettings.Settings.WebDebugPort;
            IsWebDebuggingEnabled = !string.IsNullOrEmpty(WebDebuggingPort);
            CefDiskCache = userSettings.Settings.CefDiskCache;
            // AudioDevices is populated only when IsShowAudioDevices is true for better UX.
        }

        private bool _isDesktopAutoWallpaper;
        public bool IsDesktopAutoWallpaper
        {
            get => _isDesktopAutoWallpaper;
            set
            {
                if (userSettings.Settings.DesktopAutoWallpaper != value)
                {
                    userSettings.Settings.DesktopAutoWallpaper = value;
                    UpdateSettingsConfigFile();
                }
                SetProperty(ref _isDesktopAutoWallpaper, value);
            }
        }

        private bool _isLockScreenAutoWallpaper;
        public bool IsLockScreenAutoWallpaper
        {
            get => _isLockScreenAutoWallpaper;
            set
            {
                if (userSettings.Settings.LockScreenAutoWallpaper != value)
                {
                    userSettings.Settings.LockScreenAutoWallpaper = value;
                    UpdateSettingsConfigFile();
                }
                SetProperty(ref _isLockScreenAutoWallpaper, value);
            }
        }

        private int _selectedLockScreenBlendModeIndex;
        public int SelectedLockScreenBlendModeIndex
        {
            get => _selectedLockScreenBlendModeIndex;
            set
            {
                if ((int)userSettings.Settings.LockScreenBlendMode != value)
                {
                    userSettings.Settings.LockScreenBlendMode = (LockScreenBlendMode)value;
                    UpdateSettingsConfigFile();
                }
                SetProperty(ref _selectedLockScreenBlendModeIndex, value);
            }
        }

        private int _selectedWallpaperScalingIndex;
        public int SelectedWallpaperScalingIndex
        {
            get => _selectedWallpaperScalingIndex;
            set
            {
                if (userSettings.Settings.WallpaperScaling != (WallpaperScaler)value)
                {
                    userSettings.Settings.WallpaperScaling = (WallpaperScaler)value;
                    UpdateSettingsConfigFile();
                    _ = WallpaperRestart([WallpaperType.video, WallpaperType.picture, WallpaperType.videostream, WallpaperType.gif]);
                }
                SetProperty(ref _selectedWallpaperScalingIndex, value);
            }
        }

        private int _selectedWallpaperInputMode;
        public int SelectedWallpaperInputMode
        {
            get => _selectedWallpaperInputMode;
            set
            {
                if (userSettings.Settings.InputForward != (InputForwardMode)value)
                {
                    var newSetting = (InputForwardMode)value;
                    var previousSetting = userSettings.Settings.InputForward;
                    userSettings.Settings.InputForward = newSetting;
                    UpdateSettingsConfigFile();

                    if (newSetting == InputForwardMode.mousekeyboard)
                        DesktopUtil.SetDesktopIconVisibility(false);
                    else if (previousSetting == InputForwardMode.mousekeyboard)
                        DesktopUtil.SetDesktopIconVisibility(true);
                }
                IsDesktopIconsHidden = userSettings.Settings.InputForward == InputForwardMode.mousekeyboard;
                SetProperty(ref _selectedWallpaperInputMode, value);
            }
        }

        [ObservableProperty]
        private bool isDesktopIconsHidden;

        private bool _mouseMoveOnDesktop;
        public bool MouseMoveOnDesktop
        {
            get => _mouseMoveOnDesktop;
            set
            {
                if (userSettings.Settings.MouseInputMovAlways != value)
                {
                    userSettings.Settings.MouseInputMovAlways = value;
                    UpdateSettingsConfigFile();
                }
                SetProperty(ref _mouseMoveOnDesktop, value);
            }
        }

        [ObservableProperty]
        private bool isSelectedVideoPlayerAvailable;

        private int _selectedVideoPlayerIndex;
        public int SelectedVideoPlayerIndex
        {
            get => _selectedVideoPlayerIndex;
            set
            {
                IsSelectedVideoPlayerAvailable = IsVideoPlayerAvailable((OpaloMediaPlayer)value);

                if (userSettings.Settings.VideoPlayer != (OpaloMediaPlayer)value && IsSelectedVideoPlayerAvailable)
                {
                    userSettings.Settings.VideoPlayer = (OpaloMediaPlayer)value;
                    UpdateSettingsConfigFile();
                    _ = WallpaperRestart([WallpaperType.video, WallpaperType.picture, WallpaperType.videostream]);
                }
                SetProperty(ref _selectedVideoPlayerIndex, value);
            }
        }

        private bool _videoPlayerHWDecode;
        public bool VideoPlayerHWDecode
        {
            get => _videoPlayerHWDecode;
            set
            {
                if (userSettings.Settings.VideoPlayerHwAccel != value)
                {
                    userSettings.Settings.VideoPlayerHwAccel = value;
                    UpdateSettingsConfigFile();
                    //if mpv player is also set as gif player..
                    _ = WallpaperRestart([WallpaperType.video, WallpaperType.videostream, WallpaperType.gif]);
                }
                SetProperty(ref _videoPlayerHWDecode, value);
            }
        }

        private bool _isWindowsManageVideoColor;
        public bool IsWindowsManageVideoColor
        {
            get => _isWindowsManageVideoColor;
            set
            {
                var currentValue = value ? TargetColorspaceHintMode.source : TargetColorspaceHintMode.target;
                if (userSettings.Settings.VideoTargetColorSpaceMode != currentValue)
                {
                    userSettings.Settings.VideoTargetColorSpaceMode = currentValue;
                    UpdateSettingsConfigFile();
                    _ = WallpaperRestart([WallpaperType.video, WallpaperType.videostream, WallpaperType.gif]);
                }
                SetProperty(ref _isWindowsManageVideoColor, value);
            }
        }

        [ObservableProperty]
        private bool isSelectedGifPlayerAvailable;

        private int _selectedGifPlayerIndex;
        public int SelectedGifPlayerIndex
        {
            get => _selectedGifPlayerIndex;
            set
            {
                IsSelectedGifPlayerAvailable = IsGifPlayerAvailable((OpaloGifPlayer)value);
                if (userSettings.Settings.GifPlayer != (OpaloGifPlayer)value && IsSelectedGifPlayerAvailable)
                {
                    userSettings.Settings.GifPlayer = (OpaloGifPlayer)value;
                    UpdateSettingsConfigFile();
                    _ = WallpaperRestart([WallpaperType.gif, WallpaperType.picture]);
                }
                SetProperty(ref _selectedGifPlayerIndex, value);
            }
        }

        [ObservableProperty]
        private bool isSelectedWebBrowserAvailable;

        private int _selectedWebBrowserIndex;
        public int SelectedWebBrowserIndex
        {
            get => _selectedWebBrowserIndex;
            set
            {
                IsSelectedWebBrowserAvailable = IsWebPlayerAvailable((OpaloWebBrowser)value);
                IsWebView2Required = !WebViewUtil.IsWebView2Available() && IsSelectedWebBrowserAvailable && ((OpaloWebBrowser)value) == OpaloWebBrowser.webview2;
                if (userSettings.Settings.WebBrowser != (OpaloWebBrowser)value && IsSelectedWebBrowserAvailable)
                {
                    userSettings.Settings.WebBrowser = (OpaloWebBrowser)value;
                    UpdateSettingsConfigFile();
                    _ = WallpaperRestart([WallpaperType.web, WallpaperType.webaudio, WallpaperType.url, WallpaperType.videostream]);
                }
                SetProperty(ref _selectedWebBrowserIndex, value);
            }
        }

        [ObservableProperty]
        private bool isWebView2Required;

        [ObservableProperty]
        private bool isWebView2Installing;

        [RelayCommand]
        private async Task InstallWebView2()
        {
            try
            {
                IsWebView2Installing = true;

                if (await WebViewUtil.InstallWebView2(downloader))
                {
                    // Restart wallpaper
                    _ = WallpaperRestart([WallpaperType.web, WallpaperType.webaudio, WallpaperType.url, WallpaperType.videostream]);
                    // Restart to reload WebView2 (Update changelog page.)
                    _ = commandsClient.RestartUI();
                }
                else
                {
                    LinkUtil.OpenBrowser(WebViewUtil.DownloadUrl);
                }
            }
            finally
            {
                IsWebView2Installing = false;
            }
        }

        private bool _isWebDebuggingEnabled;
        public bool IsWebDebuggingEnabled
        {
            get => _isWebDebuggingEnabled;
            set
            {
                if (SetProperty(ref _isWebDebuggingEnabled, value))
                {
                    if (value && string.IsNullOrWhiteSpace(WebDebuggingPort))
                        WebDebuggingPort = "9223";
                    else if (!value)
                        WebDebuggingPort = string.Empty;
                }
            }
        }

        private string _webDebuggingPort;
        public string WebDebuggingPort
        {
            get => _webDebuggingPort;
            set
            {
                if (userSettings.Settings.WebDebugPort != value)
                {
                    userSettings.Settings.WebDebugPort = value;
                    UpdateSettingsConfigFile();
                }
                SetProperty(ref _webDebuggingPort, value);
            }
        }

        private bool _cefDiskCache;
        public bool CefDiskCache
        {
            get => _cefDiskCache;
            set
            {
                if (userSettings.Settings.CefDiskCache != value)
                {
                    userSettings.Settings.CefDiskCache = value;
                    UpdateSettingsConfigFile();
                }
                SetProperty(ref _cefDiskCache, value);
            }
        }

        #region apprules

        [ObservableProperty]
        private bool isMusicSettingsChanged;

        private bool _isShowAudioDevices;
        public bool IsShowAudioDevices
        {
            get => _isShowAudioDevices;
            set
            {
                if (value && AudioDevices == null)
                {
                    var defaultName = i18n.GetString("TextDefault/Text");
                    var defaultIcon = "ms-appx:///Assets/icons8-audio-96.png";
                    try
                    {
                        AudioDevices = new ObservableCollection<AudioDevice>(audioDeviceFactory.GetRenderDevices());
                        var defaultDevice = audioDeviceFactory.GetDefaultRenderDevice();
                        defaultName = $"{defaultName} [{defaultDevice.Name}]";
                        defaultIcon = defaultDevice.DeviceIcon;
                    }
                    catch {
                        AudioDevices = [];
                    }
                    AudioDevices.Insert(0, new(string.Empty, defaultName, defaultIcon));
                    SelectedAudioDevice = AudioDevices.FirstOrDefault(x => x.Id == userSettings.Settings.VisualizerAudioDeviceId) ?? AudioDevices[0];
                }
                SetProperty(ref _isShowAudioDevices, value);
            }
        }

        [ObservableProperty]
        private ObservableCollection<AudioDevice> audioDevices;

        private AudioDevice _selectedAudioDevice;
        public AudioDevice SelectedAudioDevice
        {
            get => _selectedAudioDevice;
            set
            {
                if (value != null && userSettings.Settings.VisualizerAudioDeviceId != value.Id)
                {
                    userSettings.Settings.VisualizerAudioDeviceId = value.Id;
                    UpdateSettingsConfigFile();

                    IsMusicSettingsChanged = true;
                }
                SetProperty(ref _selectedAudioDevice, value);
            }
        }

        [ObservableProperty]
        private ObservableCollection<AppMusicExclusionRuleModel> appMusicExclusionRules;

        private AppMusicExclusionRuleModel _selectedAppMusicExclusionRuleItem;
        public AppMusicExclusionRuleModel SelectedAppMusicExclusionRuleItem
        {
            get => _selectedAppMusicExclusionRuleItem;
            set
            {
                SetProperty(ref _selectedAppMusicExclusionRuleItem, value);
                RemoveAppMusicExclusionRuleCommand.NotifyCanExecuteChanged();
            }
        }

        [RelayCommand]
        private async Task AddAppMusicExclusionRule()
        {
            var result = await dialogService.ShowApplicationPickerDialogAsync();
            if (result is null)
                return;

            try
            {
                var rule = appRuleFactory.CreateAppMusicExclusionRule(result.AppPath);
                if (AppMusicExclusionRules.Any(x => x.AppName.Equals(rule.AppName, StringComparison.Ordinal)))
                    return;

                AppMusicExclusionRules.Add(rule);
                IsMusicSettingsChanged = true;
                UpdateAppMusicExclusionRule();
            }
            catch { /* Failed to parse program information, ignore. */ }
        }

        [RelayCommand(CanExecute = nameof(CanRemoveAppRule))]
        private void RemoveAppMusicExclusionRule()
        {
            AppMusicExclusionRules.Remove(SelectedAppMusicExclusionRuleItem);
            IsMusicSettingsChanged = true;
            UpdateAppMusicExclusionRule();
        }

        private bool CanRemoveAppRule => SelectedAppMusicExclusionRuleItem != null;

        [RelayCommand]
        private async Task RestartMusicWallpapers()
        {
            IsMusicSettingsChanged = false;
            await WallpaperRestart([WallpaperType.web, WallpaperType.webaudio]);
        }

        [RelayCommand]
        private async Task OpenLockScreenEditor()
        {
            await dialogService.ShowLockScreenEditorDialogAsync();
        }

        private void UpdateAppMusicExclusionRule()
        {
            JsonStorage<List<AppMusicExclusionRuleModel>>.StoreData(Constants.CommonPaths.MusicAppExclusionRulesPath, AppMusicExclusionRules.ToList());
        }

        private static List<AppMusicExclusionRuleModel> GetAppMusicExclusionRule()
        {
            try
            {
                if (File.Exists(Constants.CommonPaths.MusicAppExclusionRulesPath))
                    return JsonStorage<List<AppMusicExclusionRuleModel>>.LoadData(Constants.CommonPaths.MusicAppExclusionRulesPath);
            }
            catch { /* Ignore */ }
            return [];
        }

        #endregion //apprules

        public void UpdateSettingsConfigFile()
        {
            _ = dispatcher.TryEnqueue(userSettings.Save<SettingsModel>);
        }

        private bool IsVideoPlayerAvailable(OpaloMediaPlayer mp)
        {
            return mp switch
            {
                OpaloMediaPlayer.libvlc => false, //depreciated
                OpaloMediaPlayer.libmpv => false, //depreciated
                OpaloMediaPlayer.wmf => File.Exists(Path.Combine(desktopCore.BaseDirectory, Constants.PlayerPartialPaths.WmfPath)),
                OpaloMediaPlayer.libvlcExt => File.Exists(Path.Combine(desktopCore.BaseDirectory, Constants.PlayerPartialPaths.LibVlcPath)),
                OpaloMediaPlayer.libmpvExt => false, //depreciated
                OpaloMediaPlayer.mpv => File.Exists(Path.Combine(desktopCore.BaseDirectory, Constants.PlayerPartialPaths.MpvPath)),
                OpaloMediaPlayer.vlc => File.Exists(Path.Combine(desktopCore.BaseDirectory, Constants.PlayerPartialPaths.VlcPath)),
                _ => false,
            };
        }

        private bool IsGifPlayerAvailable(OpaloGifPlayer gp)
        {
            return gp switch
            {
                OpaloGifPlayer.win10Img => false, //xaml island
                OpaloGifPlayer.libmpvExt => false,
                OpaloGifPlayer.mpv => File.Exists(Path.Combine(desktopCore.BaseDirectory, Constants.PlayerPartialPaths.MpvPath)),
                OpaloGifPlayer.libvlcExt => File.Exists(Path.Combine(desktopCore.BaseDirectory, Constants.PlayerPartialPaths.LibVlcPath)),
                _ => false,
            };
        }

        private bool IsWebPlayerAvailable(OpaloWebBrowser wp)
        {
            return wp switch
            {
                OpaloWebBrowser.cef => File.Exists(Path.Combine(desktopCore.BaseDirectory, Constants.PlayerPartialPaths.CefSharpPath)),
                OpaloWebBrowser.webview2 => File.Exists(Path.Combine(desktopCore.BaseDirectory, Constants.PlayerPartialPaths.WebView2Path)),
                _ => false,
            };
        }

        private async Task WallpaperRestart(WallpaperType[] type)
        {
            var originalWallpapers = desktopCore.Wallpapers.Where(x => type.Any(y => y == x.Category)).ToList();
            if (originalWallpapers.Any())
            {
                foreach (var item in type)
                {
                    await desktopCore.CloseWallpaper(item);
                }

                foreach (var item in originalWallpapers)
                {
                    await desktopCore.SetWallpaper(item.OpaloInfoFolderPath, item.Display.DeviceId);
                    if (userSettings.Settings.WallpaperArrangement == WallpaperArrangement.span
                        || userSettings.Settings.WallpaperArrangement == WallpaperArrangement.duplicate)
                    {
                        break;
                    }
                }
            }
        }
    }
}
