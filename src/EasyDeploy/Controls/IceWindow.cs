using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Shell;

namespace EasyDeploy.Controls
{
    /// <summary>
    /// 无边框窗口：标题栏拖动与最小化、最大化（还原）、关闭命令的处理在这里；
    /// 边框、标题栏及标题栏按钮的外观由主题样式 Themes/IceWindowStyle.xaml 定义，作为本控件的默认样式自动套用，
    /// 派生的窗口只要把根元素写成 IceWindow 即可，不需要再引用样式。
    /// 标题栏按钮显示哪些由 ResizeMode 决定：NoResize 只有关闭，CanMinimize 没有最大化（还原），其余为最小化、最大化（还原）、关闭
    /// </summary>
    [TemplatePart(Name = "PART_TitleBar", Type = typeof(FrameworkElement))]
    public class IceWindow : Window
    {
        static IceWindow()
        {
            //默认样式按该键到主题字典（Themes/Generic.xaml）中查找，派生类型共用
            DefaultStyleKeyProperty.OverrideMetadata(typeof(IceWindow), new FrameworkPropertyMetadata(typeof(IceWindow)));
        }

        public IceWindow()
        {
            //标题栏按钮使用系统命令，命令的实现绑定在窗口上
            CommandBindings.Add(new CommandBinding(SystemCommands.MinimizeWindowCommand, MinimizeWindow));
            CommandBindings.Add(new CommandBinding(SystemCommands.MaximizeWindowCommand, MaximizeWindow));
            CommandBindings.Add(new CommandBinding(SystemCommands.RestoreWindowCommand, RestoreWindow));
            CommandBindings.Add(new CommandBinding(SystemCommands.CloseWindowCommand, CloseWindow));
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            //拖动窗体
            var titleBar = this.GetTemplateChild("PART_TitleBar") as FrameworkElement;
            if (titleBar != null)
            {
                titleBar.MouseDown += TitleBar_MouseDown;
            }
        }

        /// <summary>
        /// 是否是主界面：主界面不显示窗体边框，四周留出阴影的位置（最大化时去掉阴影）；普通窗口有 1 像素边框、不留阴影位置
        /// </summary>
        public bool IsMainWindow
        {
            get { return (bool)GetValue(IsMainWindowProperty); }
            set { SetValue(IsMainWindowProperty, value); }
        }
        public static readonly DependencyProperty IsMainWindowProperty =
            DependencyProperty.Register("IsMainWindow", typeof(bool), typeof(IceWindow), new PropertyMetadata(false));

        /// <summary>
        /// 标题栏内容：显示在标题与标题栏按钮之间
        /// </summary>
        public object? TitleBarContent
        {
            get { return GetValue(TitleBarContentProperty); }
            set { SetValue(TitleBarContentProperty, value); }
        }
        public static readonly DependencyProperty TitleBarContentProperty =
            DependencyProperty.Register("TitleBarContent", typeof(object), typeof(IceWindow), new PropertyMetadata(null));

        /// <summary>
        /// 标题栏按钮组最前面附加的按钮
        /// </summary>
        public object? TitleBarLeadingButtons
        {
            get { return GetValue(TitleBarLeadingButtonsProperty); }
            set { SetValue(TitleBarLeadingButtonsProperty, value); }
        }
        public static readonly DependencyProperty TitleBarLeadingButtonsProperty =
            DependencyProperty.Register("TitleBarLeadingButtons", typeof(object), typeof(IceWindow), new PropertyMetadata(null));

        /// <summary>
        /// 拖动窗体
        /// </summary>
        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            //套用了 WindowChrome 的窗口由系统处理标题栏的拖动；按下标题栏按钮时事件也会冒泡到这里，不能进入拖动
            if (WindowChrome.GetWindowChrome(this) != null)
            {
                return;
            }

            if (e.LeftButton == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        /// <summary>
        /// 最小化窗体
        /// </summary>
        private void MinimizeWindow(object sender, ExecutedRoutedEventArgs e)
        {
            SystemCommands.MinimizeWindow(this);
        }

        /// <summary>
        /// 最大化窗体
        /// </summary>
        private void MaximizeWindow(object sender, ExecutedRoutedEventArgs e)
        {
            SystemCommands.MaximizeWindow(this);
        }

        /// <summary>
        /// 还原窗体
        /// </summary>
        private void RestoreWindow(object sender, ExecutedRoutedEventArgs e)
        {
            SystemCommands.RestoreWindow(this);
        }

        /// <summary>
        /// 关闭窗体
        /// </summary>
        private void CloseWindow(object sender, ExecutedRoutedEventArgs e)
        {
            SystemCommands.CloseWindow(this);
        }
    }
}
