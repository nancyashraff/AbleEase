using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseDomain.Exceptions
{
    public class PatientAlreadyEnrolledException : Exception
    {
        public int ConflictingProgramId { get; }
        public string ConflictingProgramName { get; }

        public PatientAlreadyEnrolledException(int programId, string programName)
            : base($"The patient is already enrolled in program '{programName}' (ID: {programId})...")
        {
            ConflictingProgramId = programId;
            ConflictingProgramName = programName;
        }
    }
}
