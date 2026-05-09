using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYM2
{


    // كلاس تجريدي (Abstract) يمثل أي عضو في النادي الرياضي
    internal abstract class GymMember
    {
        // اسم العضو (مدرب، متدرب، مدير)
        public string Name { get; set; }

        // دالة مجردة: كل كلاس يرث لازم يعيد تعريفها
        public abstract void DisplayInfo();
    }
}


