using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.Extensions.Hosting
{
#if NETSTANDARD2_0
    public static class HostEnvironmentEnvExtensions
    {
        /// <summary>
        /// Checks if the current hosting environment name is <see cref="EnvironmentName.Development" />.
        /// </summary>
        /// <param name="hostEnvironment">An instance of <see cref="IHostEnvironment" />.</param>
        /// <returns>True if the environment name is <see cref="EnvironmentName.Development" />, otherwise false.</returns>
        public static bool IsDevelopment(this IHostEnvironment hostEnvironment)
        {
            //if (hostEnvironment == null)
            //{
            //    throw new ArgumentNullException("hostingEnvironment");
            //}
            //return hostEnvironment.IsEnvironment(EnvironmentName.Development);
#pragma warning disable CS8597 // Thrown value may be null.
            throw null;
#pragma warning restore CS8597 // Thrown value may be null.
        }
    }
#endif
}
