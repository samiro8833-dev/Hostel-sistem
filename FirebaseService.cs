using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FireSharp;
using FireSharp.Config;
using FireSharp.Interfaces;

namespace Hostel_sistem
{
    public static class FirebaseService
    {
        public static IFirebaseClient Client;

        static FirebaseService()
        {
            IFirebaseConfig config = new FirebaseConfig
            {
                AuthSecret = "LE2QFAphZLvtLSBbnXOTyJfrFS68Xz2XEGnBLPKP",
                BasePath = "https://hostel-system-723a3-default-rtdb.firebaseio.com/"
            };

            Client = new FirebaseClient(config);
        }
    }
    }
