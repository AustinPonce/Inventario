using System.Linq;
using Inventario.BL;
using Inventario.MODEL;
using Xunit;

namespace Inventario.Test
{
    public class GestorInventarioTests
    {
        [Fact]
        public void ObtenerProductos_InicialContieneProductosPredefinidos()
        {
            var gestor = new GestorInventario();
            var productos = gestor.ObtenerProductos();

            Assert.NotNull(productos);
            Assert.Equal(2, productos.Count);
            Assert.Contains(productos, p => p.Nombre == "Laptop");
            Assert.Contains(productos, p => p.Nombre == "Smartphone");
        }

        [Fact]
        public void AgregarProducto_AgregaNuevoProducto()
        {
            var gestor = new GestorInventario();
            var nuevo = new Producto { Id = 3, Nombre = "Teclado", Categoria = "Periféricos", Precio = 49.99, Stock = 15 };

            gestor.AgregarProducto(nuevo);
            var productos = gestor.ObtenerProductos();

            Assert.Equal(3, productos.Count);
            Assert.Contains(productos, p => p.Id == 3 && p.Nombre == "Teclado");
        }

        [Fact]
        public void EliminarProducto_EliminaProductoExistente()
        {
            var gestor = new GestorInventario();

            var nuevo = new Producto { Id = 100, Nombre = "Mouse", Categoria = "Periféricos", Precio = 19.99, Stock = 50 };
            gestor.AgregarProducto(nuevo);

            gestor.EliminarProducto(100);
            var productos = gestor.ObtenerProductos();

            Assert.DoesNotContain(productos, p => p.Id == 100);
            Assert.Equal(2, productos.Count);
        }

        [Fact]
        public void BuscarProductosPorNombre_BusquedaParcialYCasoInsensible()
        {
            var gestor = new GestorInventario();

            var resultados = gestor.BuscarProductosPorNombre("lap");
            Assert.Single(resultados);
            Assert.Equal("Laptop", resultados.First().Nombre);


            var resultadosCat = gestor.BuscarProductosPorNombre("papelería");
            Assert.Single(resultadosCat);
            Assert.Equal("Smartphone", resultadosCat.First().Nombre);
        }

        [Fact]
        public void BuscarProductosPorCategoria_CoincideIgnorandoMayusculas()
        {
            var gestor = new GestorInventario();

            var resultados = gestor.BuscarProductosPorCategoria("tecnología");
            Assert.Single(resultados);
            Assert.Equal("Laptop", resultados.First().Nombre);
        }

        [Fact]
        public void ObtenerProductos_RetornaCopiaDeLaLista()
        {
            var gestor = new GestorInventario();
            var productos = gestor.ObtenerProductos();


            productos.Clear();

            var productosDespues = gestor.ObtenerProductos();
            Assert.Equal(2, productosDespues.Count);
        }
    }
}
