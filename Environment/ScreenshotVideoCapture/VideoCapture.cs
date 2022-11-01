using System;
using System.IO;
using NUnit.Framework;
using System.Reflection;
using System.Diagnostics;
using static AdrianD.DagUno.Automation.Environment.Configs;
using static AdrianD.DagUno.Automation.Environment.LoggerUtils;

namespace AdrianD.DagUno.Automation.Environment.ScreenshotVideoCapture
{
    public static class VideoCapture
    {
        // Folder of the running application
        public static string currentWorkingDir = Directory.GetCurrentDirectory();
        public static string currentAssemblyLocation = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        public static bool useVideoCapture = Convert.ToBoolean(File.ReadAllText(currentAssemblyLocation + @"\Environment\ScreenshotVideoCapture\VideoCaptureEnabler.txt"));
        public static (Process Process, string Name) videoReturn;

        /// <summary>
        /// Start the screen recording using ffmpeg.exe and a console process.
        /// </summary>
        /// <returns> Return a tuple with the Process and the Name of the video file to be written. </returns>
        public static (Process, string) Start()
        {
            if (useVideoCapture)
            {
                ReturnLoggerSession(false).Debug("STARTING VIDEO RECORDING"); // LOG
                var rand = new Random();
                // Name of the file to be written to -> Date Time now to string using a certain format "dd.MM.yyyy - HH_mm_ss"
                string name = string.Format("{0} - {1}.{2}", DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"), rand.Next(1000), VideoCaptureFileExtension);
                // Command to be used to pass arguments to the ffmpeg.exe application in order to create the video
                string cmd = @"-f gdigrab"
                    + " -draw_mouse " + VideoCaptureShowMousePointer
                    + " -framerate " + VideoCaptureFramerate
                    + " -t 3000 -i desktop \"" + name + "\"";
                // Create an instance of a new Process Start Info with the needed video recorder file and path 
                ProcessStartInfo pStartInf = new ProcessStartInfo(VideoCaptureExeApplicationPath)
                {
                    // Variables needed for the Process Start Info element
                    UseShellExecute = true,
                    CreateNoWindow = false,
                    WindowStyle = ProcessWindowStyle.Minimized,
                    Arguments = cmd
                };
                // Start the video recorder process with the needed information
                Process p = Process.Start(pStartInf);
                // Return the process element and the name of the file to be written
                return (p, name);
            }
            return (null, null);
        }

        /// <summary>
        /// Stop the recording by stopping the console process.
        /// </summary>
        /// <param name="process"> Process to be stopped. </param>
        /// <param name="name"> Name of the file to add to the Test Context (logs). </param>
        public static void Stop(Process process, string name)
        {
            if (useVideoCapture)
            {
                string filePath = currentWorkingDir + "\\" + name;
                if (!File.Exists(filePath))
                {
                    ReturnLoggerSession(false).Debug("Video file not found, sleeping one second to give the process enough time to create the file.");
                    System.Threading.Thread.Sleep(1000);
                }
                // In case the process was not already closed by any error in the tests
                if (!process.HasExited)
                    process.Kill(); // Kill the process
                ReturnLoggerSession(false).Debug("STOPPED THE VIDEO RECORDING"); // LOG
                ReturnLoggerSession(false).Debug("Path and name of the file created: " + currentWorkingDir + name); // LOG
                // Add the needed file to the Test Context (logs)
                TestContext.AddTestAttachment(currentWorkingDir + "\\" + name);
            }
        }
    }
}
