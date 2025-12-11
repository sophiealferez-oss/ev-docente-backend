using Domain.Entities.Periods;
using Domain.Entities.Programs;
using Domain.Specifications;
using System.Linq.Expressions;

namespace Domain.Specifications.Periods;

public class PeriodByProgramIdAndPeriodNumberSpecification : BaseSpecification<Period>
{
    public PeriodByProgramIdAndPeriodNumberSpecification(ProgramId programId, int periodNumber)
        : base(p => p.ProgramId == programId && p.PeriodNumber == periodNumber && !p.IsDeleted)
    {
    }
}
