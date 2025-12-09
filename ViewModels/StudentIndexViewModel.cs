using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using PagedList;
using MVC2.Models;
namespace MVC2.ViewModels
{
    public class StudentIndexViewModel
    {
        public IPagedList<Student> Students { get; set; }
        public string Search { get; set; }
        public IEnumerable<CampusWithCount> CampusesWithCount { get; set; }
        public string Campus { get; set; }
        public string SortBy { get; set; }
        public Dictionary<string, string> Sorts { get; set; }

        public IEnumerable<SelectListItem> CampusFilterItems
        {
            get
            {
                var allCampuses = CampusesWithCount.Select(cc => new SelectListItem
                {
                    Value = cc.CampusName,
                    Text = cc.CampusNameWithCount
                });
                return allCampuses;
            }
        }
    }

    public class CampusWithCount
    {
        public int StudentCount { get; set; }
        public string CampusName { get; set; }
        public string CampusNameWithCount
        {
            get
            {
                return CampusName + " (" + StudentCount.ToString() + ")";
            }
        }
    }
}