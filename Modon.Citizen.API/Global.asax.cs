using Modon.Citizen.API.Jobs;
using Modon.Citizen.DAL.Interfaces;
using Modon.Citizen.Logic.Interfaces;
using Quartz;
using Quartz.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Unity;

namespace Modon.Citizen.API
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);

            var container = new UnityContainer();
            UnityConfig.RegisterComponents(container);

            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            StartQuartzScheduler(container);
        }

        private void StartQuartzScheduler(IUnityContainer container)
        {
            try
            {
                Console.WriteLine("Quartz scheduler has be started");
                IScheduler scheduler = StdSchedulerFactory.GetDefaultScheduler().Result;

                // Tell Quartz to use Unity for jobs
                scheduler.JobFactory = new UnityJobFactory(container);

                scheduler.Start();

                // Define job
                IJobDetail job = JobBuilder.Create<ExpireDocumentsJob>()
                    .WithIdentity("ExpireDocumentsJob", "MaintenanceJobs")
                    .Build();

                // Immediate run
                ITrigger immediateTrigger = TriggerBuilder.Create()
                    .WithIdentity("ImmediateExpireTrigger", "MaintenanceJobs")
                    .StartNow()
                    .Build();

                // Daily midnight run
                ITrigger midnightTrigger = TriggerBuilder.Create()
                    .WithIdentity("MidnightExpireTrigger", "MaintenanceJobs")
                    .WithCronSchedule("0 0 0 * * ?")
                    .Build();

                // Repeating trigger (every 1 minute) for Test
                //ITrigger testTrigger = TriggerBuilder.Create()
                //    .WithIdentity("RepeatExpireTrigger", "MaintenanceJobs")
                //    .WithSimpleSchedule(x => x
                //        .WithIntervalInMinutes(1)
                //        .RepeatForever())
                //    .Build();

                //for Test
                //scheduler.ScheduleJob(job, new HashSet<ITrigger> { immediateTrigger, testTrigger }, true);

                scheduler.ScheduleJob(job, new HashSet<ITrigger> { immediateTrigger, midnightTrigger }, true);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Quartz scheduler failed: " + ex.Message);
            }
        }
    }
}
