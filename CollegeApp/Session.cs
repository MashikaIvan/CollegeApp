using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollegeApp
{
    public static class Session
    {
        public static rUsers CurrentUser { get; set; }

        public static bool IsAdmin => CurrentUser?.Role == "Admin";
        public static bool IsTeacher => CurrentUser?.Role == "Teacher";
        public static int? CurrentTeacherId => CurrentUser?.TeacherId;

        public static void Clear() => CurrentUser = null;
    }
}
