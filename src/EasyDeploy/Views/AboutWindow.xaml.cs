using EasyDeploy.Controls;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace EasyDeploy.Views
{
    /// <summary>
    /// AboutWindow.xaml 的交互逻辑
    /// </summary>
    public partial class AboutWindow : IceWindow
    {
        public AboutWindow()
        {
            InitializeComponent();

            this.Loaded += AboutWindow_Loaded;
        }

        /// <summary>
        /// Loaded
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AboutWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // 初始化界面信息
            // 获取系统版本号
            var vCurrentClient = Assembly.GetExecutingAssembly().GetName().Version;
            SystemVersion.Content = $"V{vCurrentClient}";
            // 获取版权声明
            Copyright.Content = $"Copyright © 2019 - {DateTime.Now.Year}";
        }

        /// <summary>
        /// 打开链接地址
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Hyperlink_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Hyperlink link)
            {
                Process.Start(new ProcessStartInfo { FileName = link.NavigateUri.AbsoluteUri, UseShellExecute = true });
            }
        }
    }
}
