using Opc.Ua;
using Opc.Ua.Client;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace XLDataCovertA
{
    internal class opcUAconnect
    {
        public static event MonitoredItemNotificationEventHandler des;
        public static async void opcUA_Client()
        {
            Session session = await UserNameConnect("opc.tcp://192.168.0.101:49320", "opcuser", "1qaz@WSX3edc");
            subscription(session);
        }
        static Task<Session> UserNameConnect(string connectstring, string username, string password)
        {
            ApplicationConfiguration configuration = new ApplicationConfiguration();
            configuration.ClientConfiguration = new ClientConfiguration();
            CertificateValidator validator = new CertificateValidator();
            validator.CertificateValidation += (se, ev) =>
            {
                if (ev.Error.StatusCode.Code == StatusCodes.BadCertificateUntrusted)
                    ev.Accept = true;
            };
            validator.UpdateAsync(new SecurityConfiguration
            {
                RejectSHA1SignedCertificates = false
            }
            );
            configuration.CertificateValidator = validator;

            return Session.Create(
              configuration,
                new ConfiguredEndpoint(
                    null,
                    new EndpointDescription(connectstring)),
                true,
                "userConnect01",
                5000,
                new UserIdentity(username, password),
                new List<string>() { }
                );
        }

        public static void subscription(Session session)
        {
            var sub = session.DefaultSubscription;
            //MonitoredItem mi01 = new MonitoredItem();
            //MonitoredItem mi02 = new MonitoredItem();
            int i = 0;
            string tagi = "";
            for (i = 1; i < 2000; i++)
            {
                MonitoredItem item = new MonitoredItem();
                if (i < 10)
                    tagi = "000" + i.ToString();
                if (i >= 10 & i < 100)
                    tagi = "00" + i.ToString();
                if (i >= 100 & i < 1000)
                    tagi = "0" + i.ToString();
                if (i >= 1000)
                    tagi = i.ToString();
                item.StartNodeId = "ns=2;s=Sim.D01.Tag" + tagi;
                item.Notification += des;
                sub.AddItem(item);
                item = null;
            }

            session.AddSubscription(sub);
            sub.Create();
        }

        //private static void Mi_Notification(MonitoredItem monitoredItem, MonitoredItemNotificationEventArgs e)
        //{
        //    var item = e.NotificationValue as MonitoredItemNotification;
        //    var ia = monitoredItem.StartNodeId.ToString().Split('.');
            
        //    Debug.Print(monitoredItem.StartNodeId.ToString() + ":" + item.Value);
        //}
    }
}
