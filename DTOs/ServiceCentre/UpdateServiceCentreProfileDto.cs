using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ServiceCenterManagement.DTOs.ServiceCentre
{
    public class UpdateServiceCentreProfileDto
    {
        [Required]
        [MaxLength(200)]
        public string BusinessName { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string OwnerName { get; set; } = string.Empty;

        [Required]
        [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90.")]
        public double Latitude { get; set; }

        [Required]
        [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180.")]
        public double Longitude { get; set; }

        /// <summary>
        /// Comma-separated list of specializations, e.g. "AC,Refrigerator,Washing Machine".
        /// </summary>
        [Required]
        public string Specializations { get; set; } = string.Empty;
    }
}
