using Application.Dtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Validators
{
    public class BaseAnalisisValidator<T> : AbstractValidator<T> where T : CreateRegistroAnalisisDto
    {
        public BaseAnalisisValidator()
        {
            RuleFor(x => x.t_cantidad_limones_total).GreaterThanOrEqualTo(0).WithMessage("La cantidad total de limones no puede ser menor a cero");

            // validación lógica de tamaños
            RuleFor(x => x)
                .Must(x => (x.t_cantidad_limones_chico + x.t_cantidad_limones_mediano + x.t_cantidad_limones_grande) <= x.t_cantidad_limones_total)
                .WithMessage("La suma de limones chico, mediano y grande no puede superar el total.");

            //validación lógica de condiciones
            RuleFor(x => x)
                .Must(x => (x.c_cantidad_limones_manchado + x.c_cantidad_limones_blando +
                            x.c_cantidad_limones_podrido + x.c_cantidad_limones_anomalo +
                            x.c_cantidad_limones_ok) <= x.t_cantidad_limones_total)
                .WithMessage("La suma de estados (manchado, podrido, etc.) no puede superar el total.");
        }

        public class CreateAnalisisValidator : BaseAnalisisValidator<CreateRegistroAnalisisDto> { }
        public class UpdateAnalisisValidator : BaseAnalisisValidator<UpdateAnalisisDto> { }
    }
}
