using System.IO;
using System.Drawing;
using NUnit.Framework;
using System.Windows.Forms;
using System.Drawing.Imaging;

namespace AdrianD.DagUno.Automation.Environment.ScreenshotVideoCapture
{
    public class ScreenshotCapture
    {
        public static void TakeScreenshotAndAddAsTestAttachment(string timestamp)
        {
            // Folder of the running application
            string currentWorkingDir = Directory.GetCurrentDirectory();
            // String to be used to set the full name and path of the image
            string imageFullPathName = currentWorkingDir + string.Format(@"\{0}.jpg", timestamp);
            // Rectangle value of a normal used screen (1920, 1080)
            Rectangle normalScreen = new Rectangle(0, 0, 1920, 1080);
            // Rectangle value of one of my tests screens
            Rectangle ADScreen = new Rectangle(0, 0, 2160, 1440);
            // Value of the boundaries for the screenshot = full screen now
            Rectangle screenBounds = Screen.PrimaryScreen.Bounds == normalScreen ? normalScreen : ADScreen;
            using (Bitmap bitmap = new Bitmap(screenBounds.Width, screenBounds.Height)) // Use bitmap image with the boundaries set above
            {
                using (Graphics g = Graphics.FromImage(bitmap)) // Use graphics from the image bitmat
                {
                    g.CopyFromScreen(Point.Empty, Point.Empty, screenBounds.Size); // Copy the elements found
                }
                bitmap.Save(imageFullPathName, ImageFormat.Jpeg); // Save the image as Jpeg --- posibility to change to other formats and remove hardcoding on format
            }
            // Add the image to the test context as an attachment
            TestContext.AddTestAttachment(imageFullPathName);
        }
    }
}
