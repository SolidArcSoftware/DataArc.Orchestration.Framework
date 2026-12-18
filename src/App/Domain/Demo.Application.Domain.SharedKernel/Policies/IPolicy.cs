using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Application.Domain.SharedKernel.Policies
{
    public interface IPolicy<TContext>
    {
        PolicyResult Apply(TContext context);
    }
}