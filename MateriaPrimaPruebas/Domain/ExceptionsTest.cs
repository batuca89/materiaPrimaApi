using Xunit;
using Domain.Exceptions;

namespace MateriaPrimaPruebas.Domain
{
    public class ExceptionsTest
    {
        [Fact]
        public void Constructor_DebeCrearExcepcionConMensaje()
        {

            var mensajeEsperado = "El nombre ya existe en el sistema";

            var excepcion = new NombreDuplicadoException(mensajeEsperado);

            Assert.NotNull(excepcion);
            Assert.Equal(mensajeEsperado, excepcion.Message);
        }

        [Fact]
        public void Constructor_DebeHeredarDeException()
        {

            var excepcion = new NombreDuplicadoException("Mensaje de prueba");
            Assert.IsAssignableFrom<Exception>(excepcion);
        }

        [Fact]
        public async Task PuedeLanzarseYCapturarseAsync()
        {

            var mensaje = "Entidad no encontrada";

            var excepcion = await Assert.ThrowsAsync<NotFoundException>(async () =>
            {
                await Task.Delay(1); 
                throw new NotFoundException(mensaje);
            });

            Assert.Equal(mensaje, excepcion.Message);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Constructor_MensajeVacio_DebeLanzarArgumentException(string mensaje)
        {
            Assert.Throws<ArgumentException>(() => new NombreDuplicadoException(mensaje));
        }


        [Fact]
        public void Constructor_ConMensajeVacio_DebeLanzarArgumentException()
        {

            string? mensajeInvalido = null;

            Action act = () => new NombreDuplicadoException(mensajeInvalido!);
            var exception = Assert.Throws<ArgumentException>(act);
            Assert.Contains("El mensaje no puede estar vacío", exception.Message);
        }

    }
}