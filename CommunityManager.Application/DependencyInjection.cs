using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using CommunityManager.Application.Interfaces;


namespace CommunityManager.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            services.AddScoped<IMemberService, Services.MemberService>();
            services.AddScoped<IMeetingService, Services.MeetingService>();
            services.AddScoped<IWorkTaskService, Services.WorkTaskService>();
            services.AddScoped<IAgreementService, Services.AgreementService>();
            services.AddScoped<IAttendanceService, Services.AttendanceService>();
            services.AddScoped<IRoleService, Services.RoleService>();
            services.AddScoped<IStatusService, Services.StatusService>();
            services.AddScoped<IActivityTypeService, Services.ActivityTypeService>();
            services.AddScoped<IMemberPhoneService, Services.MemberPhoneService>();


            return services;
        }
    }
}
