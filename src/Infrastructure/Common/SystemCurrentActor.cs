using Desic.Application.Common.Interfaces;
using Desic.Domain.Common.Interfaces;
using Desic.Domain.Labels;

namespace Desic.Infrastructure.Common;

internal sealed class SystemCurrentActor : ICurrentActor
{
    public IReadOnlyMinimalEntity Actor => SystemLabels.System;
}
