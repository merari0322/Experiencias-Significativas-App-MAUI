using System;
using System.Collections.Generic;

namespace Experiencias_Significativas_App.MAUI.Models
{
    public class ExperienceDetailResponse
    {
        public int ExperienceId { get; set; }
        public ExperienceInfo ExperienceInfo { get; set; }
        public InstitutionInfo InstitutionInfo { get; set; }
        public List<DocumentDetail> DocumentInfo { get; set; } = new();
        public List<CriteriaDetail> CriteriasDetail { get; set; } = new();
    }

    public class ExperienceInfo
    {
        public string NameExperiences { get; set; } = string.Empty;
        public DateTime Developmenttime { get; set; }
        public int StateExperienceId { get; set; }
        public string EvaluationResult { get; set; } = string.Empty;
        public string UrlPdf { get; set; } = string.Empty;
        public List<LeaderDetail> Leaders { get; set; } = new();
    }

    public class InstitutionInfo
    {
        public string Name { get; set; } = string.Empty;
        public string CodeDane { get; set; } = string.Empty;
        public IEnumerable<DepartamentInfo> Departamentes { get; set; } = new List<DepartamentInfo>();
        public IEnumerable<MunicipalityInfo> Municipalities { get; set; } = new List<MunicipalityInfo>();
    }

    public class LeaderDetail
    {
        public string Name { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }

    public class DepartamentInfo
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class MunicipalityInfo
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class DocumentDetail
    {
        public string Title { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
    }

    public class CriteriaDetail
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
