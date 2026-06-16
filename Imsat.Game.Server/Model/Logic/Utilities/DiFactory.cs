using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Imsat.Game.Model.Utilities
{
    public class DiFactory<TOutput> where TOutput : class
    {
        private readonly IServiceProvider _serviceProvider;

        public DiFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        public TOutput Create(params object[] args)
        {
            return ActivatorUtilities.CreateInstance(_serviceProvider, typeof(TOutput), args) as TOutput;
        }
    }

}
