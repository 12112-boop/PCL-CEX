using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using PCL.Core.App;
using PCL.Core.UI.Theme;

namespace PCL;

/// <summary>
///     涓€у寲璁剧疆 鈫?鑷畾涔変富棰橀厤鑹诧細鑹茬浉 / 楗卞拰搴?/ 鏄庡害 / 鑳屾櫙娓愬彉锛?///     甯﹀疄鏃堕瑙堜笌棰勮鑹插潡銆傛暣鍧楀姛鑳介渶瑕佸彛浠よВ閿佸悗鎵嶈兘浣跨敤銆?/// </summary>
public partial class PageSetupUI
{
    private bool _customThemeUiReady;
    private bool _customThemeEventsBound;

    // 鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€
    // 鍙ｄ护瑙ｉ攣
    // 鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€

    /// <summary>
    ///     瑙ｉ攣鍙ｄ护銆傚瓨鐨勬槸 SHA-256 鐨勫崄鍏繘鍒跺皬鍐欎覆锛屼笉瀛樻槑鏂囷紝
    ///     閬垮厤鏈変汉鍦ㄩ厤缃枃浠堕噷鐩存帴鐪嬪埌鍙ｄ护銆?    ///     鏀瑰彛浠ゆ椂鍙洿鏂颁笅闈㈢殑鍝堝笇甯搁噺锛屼唬鐮侀噷涓嶄繚鐣欎换浣曟槑鏂囥€?    /// </summary>
    private const string PasscodeHash =
        "630ec40ba896ccd1372143478188b1199b5f1c915ddb3ad075f86f6f0b1c9ff3";

    /// <summary>鎶婄敤鎴疯緭鍏ユ寜 UTF-8 鍙?SHA-256锛岃浆鎴愬皬鍐欏崄鍏繘鍒朵覆銆?/summary>
    private static string HashPasscode(string raw)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(raw.Trim()));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    /// <summary>閰嶇疆閿細鏄惁宸茶В閿侊紙瀛樺竷灏旓紝瑙ｉ攣鍚庝竴鐩存湁鏁堬級銆?/summary>
    private static bool IsThemeUnlocked
    {
        get => Config.Preference.Theme.CustomThemeUnlocked;
        set => Config.Preference.Theme.CustomThemeUnlocked = value;
    }

    /// <summary>鏍￠獙鍙ｄ护锛屾纭垯瑙ｉ攣銆?/summary>
    private bool TryUnlockTheme(string input, bool showError = true)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            if (showError) ShowThemeUnlockError();
            return false;
        }

        if (HashPasscode(input) == PasscodeHash)
        {
            IsThemeUnlocked = true;
            ApplyThemeUnlockState();
            return true;
        }

        if (showError) ShowThemeUnlockError();
        return false;
    }

    private void ShowThemeUnlockError()
    {
        if (HintThemeUnlock is null) return;
        HintThemeUnlock.Visibility = Visibility.Visible;
        // 鎶栧姩涓€涓嬭緭鍏ユ锛岀粰鍑洪敊璇弽棣?
        var shake = new System.Windows.Media.Animation.DoubleAnimationUsingKeyFrames();
        for (var i = 0; i < 4; i++)
        {
            var to = i % 2 == 0 ? 4d : -4d;
            shake.KeyFrames.Add(new System.Windows.Media.Animation.EasingDoubleKeyFrame(
                to, System.Windows.Media.Animation.KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(40 * (i + 1)))));
        }
        shake.KeyFrames.Add(new System.Windows.Media.Animation.EasingDoubleKeyFrame(
            0, System.Windows.Media.Animation.KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(190))));
        PanThemeLock.BeginAnimation(UIElement.OpacityProperty, null);
        PanThemeLock.RenderTransform = new TranslateTransform();
        ((TranslateTransform)PanThemeLock.RenderTransform).BeginAnimation(TranslateTransform.XProperty, shake);
    }

    /// <summary>鏍规嵁瑙ｉ攣鐘舵€佸垏鎹€屽彛浠ら棬銆嶄笌銆岃皟鑺傞潰鏉裤€嶃€?/summary>
    private void ApplyThemeUnlockState()
    {
        if (PanThemeLock is null || PanThemeUnlocked is null) return;

        var unlocked = IsThemeUnlocked;
        PanThemeLock.Visibility = unlocked ? Visibility.Collapsed : Visibility.Visible;
        PanThemeUnlocked.Visibility = unlocked ? Visibility.Visible : Visibility.Collapsed;

        if (!unlocked && TextThemePasscode is not null)
        {
            TextThemePasscode.Text = string.Empty;
            if (HintThemeUnlock is not null) HintThemeUnlock.Visibility = Visibility.Collapsed;
        }
    }

    /// <summary>銆岃В閿併€嶆寜閽€?/summary>
    private void BtnThemeUnlock_Click(object sender, MouseButtonEventArgs e)
    {
        TryUnlockTheme(TextThemePasscode?.Text ?? string.Empty);
    }

    /// <summary>鍦ㄨ緭鍏ユ閲屾寜鍥炶溅涔熷彲浠ヨВ閿併€?/summary>
    private void TextThemePasscode_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        TryUnlockTheme(TextThemePasscode?.Text ?? string.Empty);
        e.Handled = true;
    }

    // 鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€
    // 棰勮閰嶈壊
    // 鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€

    /// <summary>
    ///     30 涓璁鹃厤鑹诧紙鍚嶇О, LCH 鑹茬浉, 楗卞拰搴? 鏄庡害锛夈€?    ///     鈿?涓婚浣跨敤 Oklab/LCH 鑹茬浉锛屼笌 HSL 鑹茬浉瑙掑害涓嶅悓锛涜繖閲岀殑鑹茬浉鍊煎凡鎸夊疄娴嬫崲绠楁牎鍑嗭紝
    ///     浣胯壊鍧楃殑瀹為檯瑙傛劅涓庡悕绉扮浉绗︺€?    /// </summary>
        private static readonly (string Name, int Hue, int Sat, int Light)[] _ThemePresets =
    [
        // ── 红 / 粉 ──
        ("玫瑰红", 10, 68, 52),
        ("品红", 25, 72, 50),
        ("砖红", 45, 66, 46),
        ("珊瑚橙", 62, 70, 54),
        ("蜜桃", 70, 52, 68),
        ("樱花粉", 350, 42, 70),
        // ── 橙 / 黄 ──
        ("落日橙", 78, 72, 52),
        ("琥珀黄", 100, 70, 54),
        ("柠檬黄", 118, 68, 56),
        ("奶油黄", 105, 38, 78),
        // ── 绿 ──
        ("青柠", 135, 62, 52),
        ("森林绿", 152, 56, 40),
        ("翡翠绿", 168, 60, 46),
        ("薄荷绿", 188, 52, 54),
        // ── 青 / 蓝 ──
        ("松石绿", 205, 58, 50),
        ("湖水青", 222, 60, 50),
        ("青空", 240, 56, 56),
        ("天空蓝", 250, 62, 52),
        ("冰川蓝", 248, 40, 70),
        ("龙猫蓝", 262, 62, 50),
        ("深海蓝", 252, 58, 36),
        ("午夜蓝", 258, 52, 28),
        // ── 紫 / 靛 ──
        ("靴蓝", 272, 58, 48),
        ("紫罗兰", 302, 56, 46),
        ("葡萄紫", 318, 54, 50),
        ("薰衣草", 300, 36, 70),
        // ── 中性 ──
        ("墨黑", 265, 10, 22),
        ("石墨灰", 265, 8, 44),
        ("石灰", 265, 6, 62),
        ("银白", 265, 4, 82)
    ];

    /// <summary>鍒濆鍖栬嚜瀹氫箟涓婚鍗＄墖锛堝彧鎵ц涓€娆★級銆?/summary>
    private void InitCustomThemeCard()
    {
        if (_customThemeUiReady)
            return;
        _customThemeUiReady = true;

        BuildThemePresets();
    }

    /// <summary>閲嶆柊鍔犺浇鑷畾涔変富棰樺崱鐗囩姸鎬併€?/summary>
    private void ReloadCustomTheme()
    {
        InitCustomThemeCard();
        var theme = Config.Preference.Theme;

        // 杞藉叆鏈熼棿绂佺敤鍥炲啓锛岄伩鍏?Slider 璧嬪€兼椂瑙﹀彂 Change 瑕嗙洊閰嶇疆
        var prevAni = ModAnimation.AniControlEnabled;
        ModAnimation.AniControlEnabled += 1;
        try
        {
            CheckCustomTheme.Checked = theme.CustomThemeEnabled;
            SliderThemeHue.Value = Math.Clamp(theme.WindowHue, 0, 360);
            SliderThemeSat.Value = Math.Clamp(theme.WindowSat, 0, 100);
            SliderThemeLight.Value = Math.Clamp(theme.WindowLight, 0, 100);
            SliderThemeDelta.Value = Math.Clamp(theme.WindowDelta, 0, 90);
        }
        finally
        {
            ModAnimation.AniControlEnabled = prevAni;
        }

        // 婊戝潡鏁板€兼彁绀?
        SliderThemeHue.getHintText = new Func<object, object>(v => Math.Round(Convert.ToDouble(v)) + "掳");
        SliderThemeSat.getHintText = new Func<object, object>(v => Math.Round(Convert.ToDouble(v)) + "%");
        SliderThemeLight.getHintText = new Func<object, object>(v => Math.Round(Convert.ToDouble(v)) + "%");
        SliderThemeDelta.getHintText = new Func<object, object>(v => Math.Round(Convert.ToDouble(v)) + "掳");

        // 鏉炬墜鍚庢墠鎻愪氦骞跺簲鐢ㄤ富棰橈紝閬垮厤鎷栧姩杩囩▼涓噸寤鸿祫婧愭墦鏂紶鏍囨崟鑾凤紙鍙敞鍐屼竴娆★級
        if (!_customThemeEventsBound)
        {
            _customThemeEventsBound = true;
            foreach (var slider in new[] { SliderThemeHue, SliderThemeSat, SliderThemeLight, SliderThemeDelta })
                slider.DragCompleted += (_, _) => CommitCustomTheme();
        }

        RefreshCustomThemePreview();
        RefreshThemeSlidersEnabled();
        ApplyThemeUnlockState();

        // 姣忔杩涘叆椤甸潰閮介噸寤洪璁捐壊鍧楋紝纭繚璺熼殢褰撳墠娣辨祬鑹叉ā寮?
        BuildThemePresets();
    }

    private void RefreshThemeSlidersEnabled()
    {
        var enabled = CheckCustomTheme.Checked == true;
        if (PanThemePreview is not null)
            PanThemePreview.Opacity = enabled ? 1d : 0.45d;
    }

    /// <summary>銆屽惎鐢ㄨ嚜瀹氫箟閰嶈壊銆嶅紑鍏炽€?/summary>
    private void CheckCustomTheme_Change(object senderRaw, bool user)
    {
        if (ModAnimation.AniControlEnabled != 0)
            return;

        var enabled = CheckCustomTheme.Checked == true;
        Config.Preference.Theme.CustomThemeEnabled = enabled;
        RefreshThemeSlidersEnabled();

        try
        {
            ThemeService.RefreshColorMode();
        }
        catch
        {
            // 蹇界暐鍒锋柊澶辫触
        }
    }

    /// <summary>婊戝潡鍊煎彉鍖栵細鍙埛鏂伴瑙堬紙閲嶉噺绾ф彁浜ゆ斁鍒?DragCompleted锛夈€?/summary>
    private void SliderCustomThemeChange(object senderRaw, bool user)
    {
        if (ModAnimation.AniControlEnabled != 0)
            return;

        // 棰勮鍧楁槸绾瑙夋洿鏂帮紝涓嶅奖鍝嶉紶鏍囨崟鑾?
        RefreshCustomThemePreview();

        // 闈炴嫋鍔ㄥ満鏅紙閿洏璋冩暣銆佺▼搴忚祴鍊硷級鐩存帴鎻愪氦
        if (!IsAnyThemeSliderDragging())
            CommitCustomTheme();
    }

    /// <summary>鏄惁鏈変富棰樻粦鍧楁鍦ㄨ鎷栧姩銆?/summary>
    private bool IsAnyThemeSliderDragging()
    {
        return ModMain.dragControl is not null &&
               (ReferenceEquals(ModMain.dragControl, SliderThemeHue) ||
                ReferenceEquals(ModMain.dragControl, SliderThemeSat) ||
                ReferenceEquals(ModMain.dragControl, SliderThemeLight) ||
                ReferenceEquals(ModMain.dragControl, SliderThemeDelta));
    }

    /// <summary>鎶婂綋鍓嶆粦鍧楀€煎啓鍏ラ厤缃苟搴旂敤銆?/summary>
    private void CommitCustomTheme()
    {
        var theme = Config.Preference.Theme;
        theme.WindowHue = SliderThemeHue.Value;
        theme.WindowSat = SliderThemeSat.Value;
        theme.WindowLight = SliderThemeLight.Value;
        theme.WindowDelta = SliderThemeDelta.Value;

        if (theme.CustomThemeEnabled)
        {
            try
            {
                ThemeService.RefreshColorMode();
            }
            catch
            {
                // 蹇界暐
            }
        }
    }

    /// <summary>鍒锋柊棰勮鑹叉澘锛堜笌 ThemeService 浣跨敤鐩稿悓鐨?LCH 绠楁硶锛屼繚璇佹墍瑙佸嵆鎵€寰楋級銆?/summary>
    private void RefreshCustomThemePreview()
    {
        if (PanThemePreview is null)
            return;

        var hue = SliderThemeHue.Value;
        var sat = SliderThemeSat.Value;
        var light = SliderThemeLight.Value;
        var delta = SliderThemeDelta.Value;

        // 涓?ThemeService._GetCustomThemeArgs 瀹屽叏涓€鑷寸殑鎹㈢畻
        var lightAdj = (Math.Clamp(light, 0, 100) - 50) / 50d;
        var chromaAdj = (Math.Clamp(sat, 0, 100) - 50) / 50d;
        var tone = ThemeService.CurrentTone;

        // 鍙栬壊鏉夸腑鐨勪富鑹茶皟锛圕olorBrush3 瀵瑰簲 tone.L3/C3锛?
        var main = LabColor.FromLch(AdjustLinear(tone.L3, lightAdj), AdjustLinear(tone.C3, chromaAdj), hue);
        PanThemePreview.Background = new SolidColorBrush((Color)main);

        // 鍥涗釜灞傜骇鑹诧紙瀵瑰簲涓婚鐨?1/2/3/5 灞傦級
        PrevSwatch0.Background = Swatch(LabColor.FromLch(AdjustLinear(tone.L1, lightAdj * 0.1), AdjustLinear(tone.C1, chromaAdj * 0.25), hue));
        PrevSwatch1.Background = Swatch(LabColor.FromLch(AdjustLinear(tone.L2, lightAdj), AdjustLinear(tone.C2, chromaAdj), hue));
        PrevSwatch2.Background = Swatch(LabColor.FromLch(AdjustLinear(tone.L3, lightAdj), AdjustLinear(tone.C3, chromaAdj), hue));
        PrevSwatch3.Background = Swatch(LabColor.FromLch(AdjustLinear(tone.L5, lightAdj), AdjustLinear(tone.C5, chromaAdj), hue));

        // 鎸夐挳鐢ㄧ 2 灞傞珮浜壊
        PrevButton.Background = Swatch(LabColor.FromLch(AdjustLinear(tone.L2, lightAdj), AdjustLinear(tone.C2, chromaAdj), hue));

        PrevHslText.Text = $"H {hue}掳  S {sat}%  L {light}%  螖 {delta}掳";

        // 鎵嬪姩璋冩粦鍧楀悗鍚屾棰勮楂樹寒锛堟棤鍖归厤鍒欐竻闄わ級
        SyncPresetHighlight();
    }

    private static SolidColorBrush Swatch(LabColor color) => new((Color)color);

    /// <summary>涓?ThemeService._AdjustLinear 涓€鑷寸殑闈炲绉扮嚎鎬ф彃鍊笺€?/summary>
    private static double AdjustLinear(double value, double adjustment)
    {
        if (adjustment == 0) return value;
        value = Math.Clamp(value, 0.0, 1.0);
        adjustment = Math.Clamp(adjustment, -1.0, 1.0);
        return adjustment > 0
            ? value + (1.0 - value) * adjustment
            : value + value * adjustment;
    }

    /// <summary>鐢熸垚 30 涓甫鍚嶇О鏍囨敞鐨勯璁捐壊鍧楋紙棰滆壊涓庡惎鐢ㄥ悗鐨勫疄闄呮晥鏋滀竴鑷达級銆?/summary>
    private void BuildThemePresets()
    {
        if (PanThemePresets is null)
            return;

        PanThemePresets.Children.Clear();
        _presetBorders.Clear();
        var tone = ThemeService.CurrentTone;

        foreach (var (name, hue, sat, light) in _ThemePresets)
        {
            var lightAdj = (Math.Clamp(light, 0, 100) - 50) / 50d;
            var chromaAdj = (Math.Clamp(sat, 0, 100) - 50) / 50d;
            var color = (Color)LabColor.FromLch(AdjustLinear(tone.L3, lightAdj), AdjustLinear(tone.C3, chromaAdj), hue);

            // 鑹插潡
            var swatch = new Border
            {
                Width = 34,
                Height = 34,
                CornerRadius = new CornerRadius(8),
                Background = new SolidColorBrush(color),
                BorderThickness = new Thickness(2),
                BorderBrush = new SolidColorBrush(Colors.Transparent),
                Cursor = Cursors.Hand,
                HorizontalAlignment = HorizontalAlignment.Center,
                ToolTip = $"{name}  (H {hue}掳  S {sat}%  L {light}%)"
            };

            // 鍚嶇О鏍囨敞
            var label = new TextBlock
            {
                Text = name,
                FontSize = 10.5,
                Opacity = 0.72,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 4, 0, 0),
                TextTrimming = TextTrimming.CharacterEllipsis
            };

            var item = new StackPanel
            {
                Width = 62,
                Margin = new Thickness(0, 0, 6, 10),
                Cursor = Cursors.Hand
            };
            item.Children.Add(swatch);
            item.Children.Add(label);

            var h = hue;
            var s = sat;
            var li = light;
            var nm = name;
            var sw = swatch;
            item.MouseLeftButtonUp += (_, _) =>
            {
                ApplyThemePreset(h, s, li);
                HighlightPreset(sw, nm);
            };
            swatch.MouseLeftButtonUp += (_, _) =>
            {
                ApplyThemePreset(h, s, li);
                HighlightPreset(sw, nm);
            };

            _presetBorders[name] = swatch;
            PanThemePresets.Children.Add(item);
        }

        // 楂樹寒褰撳墠鍖归厤鐨勯璁?
        SyncPresetHighlight();
    }

    private readonly Dictionary<string, Border> _presetBorders = new();
    private string? _activePreset;

    /// <summary>楂樹寒閫変腑鐨勯璁捐壊鍧楋紙鎻忕櫧杈?+ 鏀惧ぇ + 鏄剧ず瀵瑰嬀锛夈€?/summary>
    private void HighlightPreset(Border swatch, string name)
    {
        _activePreset = name;
        foreach (var b in _presetBorders.Values)
        {
            b.BorderThickness = new Thickness(2);
            b.BorderBrush = new SolidColorBrush(Colors.Transparent);
            b.RenderTransform = Transform.Identity;
        }

        swatch.BorderThickness = new Thickness(3);
        swatch.BorderBrush = new SolidColorBrush(Colors.White);
        swatch.RenderTransformOrigin = new Point(0.5, 0.5);
        swatch.RenderTransform = new ScaleTransform(1.12, 1.12);
    }

    /// <summary>鏍规嵁褰撳墠 HSL 鍊煎弽鏌ュ苟楂樹寒鍖归厤鐨勯璁俱€?/summary>
    private void SyncPresetHighlight()
    {
        if (_presetBorders.Count == 0)
            return;

        var hue = SliderThemeHue.Value;
        var sat = SliderThemeSat.Value;
        var light = SliderThemeLight.Value;

        foreach (var (name, h, s, l) in _ThemePresets)
        {
            if (h == hue && s == sat && l == light && _presetBorders.TryGetValue(name, out var border))
            {
                HighlightPreset(border, name);
                return;
            }
        }

        // 鏃犲尮閰嶅垯娓呴櫎楂樹寒
        _activePreset = null;
        foreach (var b in _presetBorders.Values)
        {
            b.BorderThickness = new Thickness(2);
            b.BorderBrush = new SolidColorBrush(Colors.Transparent);
            b.RenderTransform = Transform.Identity;
        }
    }

    private void ApplyThemePreset(int hue, int sat, int light)
    {
        CheckCustomTheme.Checked = true;
        Config.Preference.Theme.CustomThemeEnabled = true;

        SliderThemeHue.Value = hue;
        SliderThemeSat.Value = sat;
        SliderThemeLight.Value = light;

        var theme = Config.Preference.Theme;
        theme.WindowHue = hue;
        theme.WindowSat = sat;
        theme.WindowLight = light;

        RefreshCustomThemePreview();
        RefreshThemeSlidersEnabled();

        // 璁╃晫闈㈢珛鍗虫崲鎴愭柊閰嶈壊
        try
        {
            ThemeService.RefreshColorMode();
        }
        catch
        {
            // 鍒锋柊澶辫触鏃朵繚鎸佸綋鍓嶉厤鑹?
        }
    }

    private void BtnThemeReset_Click(object sender, MouseButtonEventArgs e)
    {
        CheckCustomTheme.Checked = false;
        Config.Preference.Theme.CustomThemeEnabled = false;

        SliderThemeHue.Value = 264;
        SliderThemeSat.Value = 50;
        SliderThemeLight.Value = 50;
        SliderThemeDelta.Value = 30;

        var theme = Config.Preference.Theme;
        theme.WindowHue = 264;
        theme.WindowSat = 50;
        theme.WindowLight = 50;
        theme.WindowDelta = 30;

        RefreshCustomThemePreview();
        RefreshThemeSlidersEnabled();

        try
        {
            ThemeService.RefreshColorMode();
        }
        catch
        {
            // 蹇界暐
        }
    }
}
