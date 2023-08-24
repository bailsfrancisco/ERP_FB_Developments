namespace ERP.Web.Areas.Catalog.Models
{
    public class BrandViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int ConcurrencyToken { get; set; }
    }
}