using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoCaT
{
    public static class AlarmManager
    {
        public static void Check(ImuStatus imu)
        {
            if (!imu.IsOk)
            {
                var alarm = new AlarmRecord
                {
                    Time = DateTime.Now,
                    ImuId = imu.Id,
                    Message = imu.AlarmMsg ?? "异常"
                };

                UiEventBus.AlarmTriggered?.Invoke(alarm);
            }
        }
    }
}
