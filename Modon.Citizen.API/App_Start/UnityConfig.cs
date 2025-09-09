using Microsoft.Xrm.Sdk;
using Modon.Citizen.API.Jobs;
using Modon.Citizen.DAL.Interfaces;
using Modon.Citizen.DAL.Repositories;
using Modon.Citizen.DAL.Services;
using Modon.Citizen.Logic.Interfaces;
using Modon.Citizen.Logic.Services;
using System;
using System.Web.Http;
using System.Web.Mvc;
using Unity;
using Unity.Injection;
using Unity.Lifetime;
using Unity.WebApi;

namespace Modon.Citizen.API
{
    public static class UnityConfig
    {
        public static void RegisterComponents(IUnityContainer container)
        {
            container.RegisterInstance<IOrganizationService>(CrmServiceManager.GetService());

            //DAL
            container.RegisterType<ICitizenRepository, CitizenRepository>(new HierarchicalLifetimeManager());
            container.RegisterType<IRequestRepository, RequestRepository>(new HierarchicalLifetimeManager());
            container.RegisterType<IDocumentRepository, DocumentRepository>(new HierarchicalLifetimeManager());
            container.RegisterType<IAnnotationRepository, AnnotationRepository>(new HierarchicalLifetimeManager());

            //Logic
            container.RegisterType<ICitizenService, CitizenService>(new HierarchicalLifetimeManager());
            container.RegisterType<IRequestService, RequestService>(new HierarchicalLifetimeManager());
            container.RegisterType<IDocumentService, DocumentService>(new HierarchicalLifetimeManager());

            // Quaertz
            container.RegisterType<ExpireDocumentsJob>(new HierarchicalLifetimeManager());

            GlobalConfiguration.Configuration.DependencyResolver = new Unity.WebApi.UnityDependencyResolver(container);
        }
    }
}
 