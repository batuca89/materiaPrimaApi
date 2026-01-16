using Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
    public class UpdateAnalisisDto : CreateRegistroAnalisisDto
    {
        public int cod_analisis { get; set; }
        public bool? activo { get; set; }
    }
}
