using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Client;
using Microsoft.Xrm.Tooling.Connector;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.ServiceModel.Description;
using System.Text;
using System.Threading.Tasks;
using System.Web.Services.Description;

namespace Modon.Citizen.DAL.Services
{
    public class CrmServiceManager
    {
        private static IOrganizationService _Service;
        private static readonly object _lock = new object();

        // private constructor to prevent instantiation
        private CrmServiceManager() { }

        public static IOrganizationService GetService()
        {
            if (_Service == null)
            {
                lock (_lock)
                {
                    if (_Service == null)
                    {
                      
                        //On-Premises
                        string url = ConfigurationManager.AppSettings["Url"];
                        string domain = ConfigurationManager.AppSettings["Domain"];
                        string username = ConfigurationManager.AppSettings["Username"];
                        string password = ConfigurationManager.AppSettings["Password"];



                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                        ClientCredentials devCredentials = new ClientCredentials();
                        devCredentials.UserName.UserName = $@"{domain}\{username}";
                        devCredentials.UserName.Password = password;
                        Uri devServiceUri = new Uri(url);
                        OrganizationServiceProxy devProxy = new OrganizationServiceProxy(devServiceUri, null, devCredentials, null);
                        devProxy.EnableProxyTypes();
                        _Service = (IOrganizationService)devProxy;

                    }
                }
            }
            return _Service;
        }
    }

}

