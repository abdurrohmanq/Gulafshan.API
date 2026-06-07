using System.ComponentModel.DataAnnotations;

namespace Gulafshan.Paging
{
    public record PagingRequest : IPagingRequest, ISortingRequest
    {
        [Required]
        public int Page { get; set; }

        [Required]
        public int PageSize { get; set; } = 100;

        public string? SortBy { get; set; }
    }
}
