using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MANAPSAL_IT201WM_LABACT1_FINAL
{
    public class ReservationClass
    {
        public string PlateNumber;
        public int HoursParked;
        public string AssignedSlot;
        public string VehicleInfo;

        public double StandardFee = 300;
        public double ServiceCharge = 20;
        public double OvertimeFee;
        public double TotalFee;

        public ReservationClass(string plateNumber, string hoursParked, string assignedSlot, string vehicleInfo)
        {
            PlateNumber = plateNumber;
            AssignedSlot = assignedSlot;
            VehicleInfo = vehicleInfo;

            int hours = 0;
            int.TryParse(hoursParked, out hours);
            HoursParked = hours;

            OvertimeFee = 0;
            if (hours > 8)
            {
                OvertimeFee = (hours - 8) * 5;
            }

            TotalFee = StandardFee + ServiceCharge + OvertimeFee;
        }

        public void ShowCurrentTransaction(System.Windows.Forms.Label platenumber, System.Windows.Forms.Label vehicleinfo, System.Windows.Forms.Label hoursparked, System.Windows.Forms.Label assignedslot, System.Windows.Forms.Label standardfee, System.Windows.Forms.Label servicefee, System.Windows.Forms.Label totalfee, System.Windows.Forms.Label overtimefee)
        {
            platenumber.Text = PlateNumber;
            vehicleinfo.Text = VehicleInfo;
            hoursparked.Text = HoursParked.ToString();
            assignedslot.Text = AssignedSlot;

            standardfee.Text = StandardFee.ToString("0");
            servicefee.Text = ServiceCharge.ToString("0");
            overtimefee.Text = OvertimeFee.ToString("0");
            totalfee.Text = TotalFee.ToString("0");
        }
    }
}
