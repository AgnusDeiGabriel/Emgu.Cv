using System;
using Emgu.CV;


class Program
{
    static void Main(string[] args)
    {
        VideoCapture cam = new VideoCapture(0);

        while (true)
        {
            Mat frame = cam.QueryFrame();
            if (frame != null)
            {
                CvInvoke.Imshow("Camera", frame);
            }

            if (CvInvoke.WaitKey(1) == 27) // ESC
                break;
        }

        cam.Dispose();
        CvInvoke.DestroyAllWindows();
    }
}