using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;

namespace PCL;

/// <summary>
///     带动画的启动画面：缩放淡入 + 光晕扩散 + 图标轻微呼吸。
///     替代 WPF 自带 SplashScreen（只能显示静态小图）。
/// </summary>
public partial class WindowSplash
{
    public WindowSplash(string iconUri)
    {
        InitializeComponent();

        // 用高分辨率图标，避免自带 SplashScreen 按 16px 渲染导致过小
        try
        {
            var image = new BitmapImage();
            image.BeginInit();
            image.UriSource = new Uri("pack://application:,,,/" + iconUri, UriKind.Absolute);
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.EndInit();
            image.Freeze();
            ImgLogo.Source = image;
        }
        catch
        {
            // 图标加载失败时静默降级，不阻塞启动
        }

        Loaded += (_, _) => PlayIntro();
    }

    private void PlayIntro()
    {
        var speed = Math.Max(0.2, ModAnimation.aniSpeed);

        // 整体淡入 + 缩放回弹
        var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(260 / speed))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        PanRoot.BeginAnimation(OpacityProperty, fadeIn);

        var scaleX = new DoubleAnimation(0.82, 1, TimeSpan.FromMilliseconds(420 / speed))
        {
            EasingFunction = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.35 }
        };
        var scaleY = scaleX.Clone();
        ScaleRoot.BeginAnimation(ScaleTransform.ScaleXProperty, scaleX);
        ScaleRoot.BeginAnimation(ScaleTransform.ScaleYProperty, scaleY);

        // 光晕环扩散后淡出
        var ringFade = new DoubleAnimation(0, 0.9, TimeSpan.FromMilliseconds(180 / speed))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        var ringOut = new DoubleAnimation(0.9, 0, TimeSpan.FromMilliseconds(520 / speed))
        {
            BeginTime = TimeSpan.FromMilliseconds(180 / speed),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
        };
        var ringScaleX = new DoubleAnimation(0.92, 1.35, TimeSpan.FromMilliseconds(700 / speed))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        var ringScaleY = ringScaleX.Clone();

        var ringTransform = new ScaleTransform(1, 1);
        RingGlow.RenderTransform = ringTransform;
        RingGlow.RenderTransformOrigin = new Point(0.5, 0.5);

        var ringGroup = new Storyboard();
        ringGroup.Children.Add(ringFade);
        Storyboard.SetTarget(ringFade, RingGlow);
        Storyboard.SetTargetProperty(ringFade, new PropertyPath(OpacityProperty));
        ringGroup.Children.Add(ringOut);
        Storyboard.SetTarget(ringOut, RingGlow);
        Storyboard.SetTargetProperty(ringOut, new PropertyPath(OpacityProperty));
        ringGroup.Children.Add(ringScaleX);
        Storyboard.SetTarget(ringScaleX, ringTransform);
        Storyboard.SetTargetProperty(ringScaleX, new PropertyPath(ScaleTransform.ScaleXProperty));
        ringGroup.Children.Add(ringScaleY);
        Storyboard.SetTarget(ringScaleY, ringTransform);
        Storyboard.SetTargetProperty(ringScaleY, new PropertyPath(ScaleTransform.ScaleYProperty));
        ringGroup.Begin();

        // 图标持续呼吸，让启动画面"活"起来
        var breathe = new DoubleAnimation(1.0, 1.045, TimeSpan.FromMilliseconds(900 / speed))
        {
            AutoReverse = true,
            RepeatBehavior = RepeatBehavior.Forever,
            EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
        };
        var logoTransform = new ScaleTransform(1, 1);
        ImgLogo.RenderTransform = logoTransform;
        ImgLogo.RenderTransformOrigin = new Point(0.5, 0.5);
        logoTransform.BeginAnimation(ScaleTransform.ScaleXProperty, breathe);
        logoTransform.BeginAnimation(ScaleTransform.ScaleYProperty, breathe.Clone());
    }

    /// <summary>淡出后关闭启动画面。</summary>
    public void FadeOutAndClose(TimeSpan duration)
    {
        var fade = new DoubleAnimation(PanRoot.Opacity, 0, duration)
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
        };
        fade.Completed += (_, _) =>
        {
            try
            {
                Close();
            }
            catch
            {
                // 已关闭时忽略
            }
        };
        PanRoot.BeginAnimation(OpacityProperty, fade);
    }
}
