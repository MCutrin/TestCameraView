using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Maui.Views;

namespace TestCameraView
{
    internal class LinkerPleaseInclude
    {
        public void Include(CameraView cameraView)
        {
            cameraView.HandlerChanged += (s, e) => { };
            cameraView.MediaCaptured += (s, e) => { };
        }
    }
}
