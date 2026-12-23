using CliWrap;
using CliWrap.EventStream;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using System.Management;
using System.Diagnostics;

namespace EasyDeploy.Helpers
{
    /// <summary>
    /// 命令行交互帮助类
    /// </summary>
    public class CliWrapHelper
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="workingDirectory">工作目录</param>
        /// <param name="applicationName">应用名称</param>
        /// <param name="withArguments">参数</param>
        public CliWrapHelper(string? workingDirectory, string? applicationName, string[]? withArguments = null)
        {
            _workingDirectory = workingDirectory;
            _applicationName = applicationName;
            _withArguments = withArguments;
        }

        /// <summary>
        /// 工作目录
        /// </summary>
        private string? _workingDirectory { get; set; }

        /// <summary>
        /// 应用名称
        /// </summary>
        private string? _applicationName { get; set; }

        /// <summary>
        /// 参数
        /// </summary>
        private string[]? _withArguments { get; set; }

        /// <summary>
        /// 命令行
        /// </summary>
        private Command? _cmd { get; set; }

        /// <summary>
        /// 启动线程 ID
        /// </summary>
        public int threadID { get; set; }

        /// <summary>
        /// 启动失败原因（进程未能创建时记录，用于启动确认立即失败）
        /// </summary>
        public string? StartError { get; private set; }

        /// <summary>
        /// 启动命令事件
        /// </summary>
        public event Action<string>? StartedCommandEvent;

        /// <summary>
        /// 标准输出命令事件
        /// </summary>
        public event Action<string>? StandardOutputCommandEvent;

        /// <summary>
        /// 标准错误命令事件
        /// </summary>
        public event Action<string>? StandardErrorCommandEvent;

        /// <summary>
        /// 退出命令事件
        /// 非正常退出一般不会执行这里
        /// </summary>
        public event Action<string>? ExitedCommandEvent;

        /// <summary>
        /// 启动
        /// </summary>
        public bool Start()
        {
            if (!string.IsNullOrEmpty(_applicationName))
            {
                if (!string.IsNullOrEmpty(_workingDirectory))
                {
                    if (!PathHelper.IsAbsolutePath(_workingDirectory))
                    {
                        // 以开机自启方式启动，运行目录为 C:\\Windows\\System32，避免目录异常，相对路径都修改为绝对路径后调用
                        _workingDirectory = PathHelper.RelativeToAbsolute(_workingDirectory, AppDomain.CurrentDomain.BaseDirectory);
                    }
                    _cmd = Cli.Wrap($"{_workingDirectory}\\{_applicationName}").WithWorkingDirectory($"{_workingDirectory}");
                }
                else
                {
                    _cmd = Cli.Wrap($"{_applicationName}");
                }
                if (_withArguments != null)
                {
                    _cmd = _cmd.WithArguments(_withArguments);
                }
                // 启动或读取输出失败时通过延续任务记录日志，避免异常被静默吞掉导致启动无法确认
                _ = Task.Run(async () =>
                  {
                      await foreach (var cmdEvent in _cmd.ListenAsync())
                      {
                          switch (cmdEvent)
                          {
                              case StartedCommandEvent started:
                                  //Console.WriteLine($"Process started; ID: {started.ProcessId}");
                                  threadID = started.ProcessId;
                                  StartedCommandEvent?.Invoke($"{started.ProcessId}");
                                  break;
                              case StandardOutputCommandEvent stdOut:
                                  //Console.WriteLine($"Out> {stdOut.Text}");
                                  StandardOutputCommandEvent?.Invoke($"{stdOut.Text}");
                                  break;
                              case StandardErrorCommandEvent stdErr:
                                  //Console.WriteLine($"Err> {stdErr.Text}");
                                  StandardErrorCommandEvent?.Invoke($"{stdErr.Text}");
                                  break;
                              case ExitedCommandEvent exited:
                                  //Console.WriteLine($"Process exited; Code: {exited.ExitCode}");
                                  ExitedCommandEvent?.Invoke($"{exited.ExitCode}");
                                  break;
                          }
                      }
                  }).ContinueWith(task =>
                  {
                      // 记录启动失败原因，供启动确认轮询立即失败，避免盲目重试
                      StartError = task.Exception?.GetBaseException().Message;
                      NLogHelper.SaveError($"Command:{_applicationName},{task.Exception?.GetBaseException()}");
                  }, TaskContinuationOptions.OnlyOnFaulted);
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 结束
        /// </summary>
        public void Stop()
        {
            PidHelper.KillProcessAndChildren(threadID);
        }
    }
}
