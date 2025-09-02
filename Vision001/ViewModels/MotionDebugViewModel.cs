using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vision001.Views;

namespace Vision001.ViewModels
{
    public class MotionDebugViewModel
    {
        private MotionDebugView _motionDebugView;

        public MotionDebugViewModel(MotionDebugView motionDebugView)
        {
            _motionDebugView = motionDebugView;
        }
    }
}