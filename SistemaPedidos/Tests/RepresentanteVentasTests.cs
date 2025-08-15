using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SistemaPedidos.Controllers;
using SistemaPedidos.Models;

namespace SistemaPedidos.Tests
{
    [TestClass]
    public class RepresentanteVentasTests
    {
        private RepresentanteController _controller;
        private RepresentanteVentas _representanteValido;

        [TestInitialize]
        public void Setup()
        {
            _controller = new RepresentanteController();
            _representanteValido = new RepresentanteVentas
            {
                NumEmpl = "EMP001",
                Nombre = "Juan Pérez García",
                Edad = 25,
                Cargo = "Vendedor Senior",
                FechaContrato = DateTime.Today.AddMonths(-6),
                Cuota = 50000m,
                Ventas = 75000m
            };
        }

        #region Pruebas del Modelo

        [TestMethod]
        public void RepresentanteVentas_DatosValidos_ModeloValido()
        {
            // Arrange
            var representante = _representanteValido;
            var context = new ValidationContext(representante);
            var results = new List<ValidationResult>();

            // Act
            bool isValid = Validator.TryValidateObject(representante, context, results, true);

            // Assert
            Assert.IsTrue(isValid, "El modelo debe ser válido con datos correctos");
            Assert.AreEqual(0, results.Count, "No debe haber errores de validación");
        }

        [TestMethod]
        public void RepresentanteVentas_CamposObligatoriosVacios_ModeloInvalido()
        {
            // Arrange
            var representante = new RepresentanteVentas();
            var context = new ValidationContext(representante);
            var results = new List<ValidationResult>();

            // Act
            bool isValid = Validator.TryValidateObject(representante, context, results, true);

            // Assert
            Assert.IsFalse(isValid, "El modelo debe ser inválido con campos obligatorios vacíos");
            Assert.IsTrue(results.Count >= 6, "Debe haber al menos 6 errores de validación para los campos obligatorios");
        }

        [TestMethod]
        public void RepresentanteVentas_EdadMenorA18_ModeloInvalido()
        {
            // Arrange
            var representante = _representanteValido;
            representante.Edad = 17;
            var context = new ValidationContext(representante);
            var results = new List<ValidationResult>();

            // Act
            bool isValid = Validator.TryValidateObject(representante, context, results, true);

            // Assert
            Assert.IsFalse(isValid, "El modelo debe ser inválido con edad menor a 18");
            Assert.IsTrue(results.Any(r => r.MemberNames.Contains("Edad")), "Debe haber un error de validación para la edad");
        }

        [TestMethod]
        public void RepresentanteVentas_CuotaNegativa_ModeloInvalido()
        {
            // Arrange
            var representante = _representanteValido;
            representante.Cuota = -100m;
            var context = new ValidationContext(representante);
            var results = new List<ValidationResult>();

            // Act
            bool isValid = Validator.TryValidateObject(representante, context, results, true);

            // Assert
            Assert.IsFalse(isValid, "El modelo debe ser inválido con cuota negativa");
            Assert.IsTrue(results.Any(r => r.MemberNames.Contains("Cuota")), "Debe haber un error de validación para la cuota");
        }

        [TestMethod]
        public void RepresentanteVentas_VentasNegativas_ModeloInvalido()
        {
            // Arrange
            var representante = _representanteValido;
            representante.Ventas = -50m;
            var context = new ValidationContext(representante);
            var results = new List<ValidationResult>();

            // Act
            bool isValid = Validator.TryValidateObject(representante, context, results, true);

            // Assert
            Assert.IsFalse(isValid, "El modelo debe ser inválido con ventas negativas");
            Assert.IsTrue(results.Any(r => r.MemberNames.Contains("Ventas")), "Debe haber un error de validación para las ventas");
        }

        [TestMethod]
        public void RepresentanteVentas_NombreMuyLargo_ModeloInvalido()
        {
            // Arrange
            var representante = _representanteValido;
            representante.Nombre = new string('A', 101); // 101 caracteres
            var context = new ValidationContext(representante);
            var results = new List<ValidationResult>();

            // Act
            bool isValid = Validator.TryValidateObject(representante, context, results, true);

            // Assert
            Assert.IsFalse(isValid, "El modelo debe ser inválido con nombre muy largo");
            Assert.IsTrue(results.Any(r => r.MemberNames.Contains("Nombre")), "Debe haber un error de validación para el nombre");
        }

        #endregion

        #region Pruebas del Controlador

        [TestMethod]
        public void Crear_GET_RetornaVista()
        {
            // Act
            var result = _controller.Crear() as ViewResult;

            // Assert
            Assert.IsNotNull(result, "Debe retornar una vista");
            Assert.IsNull(result.Model, "El modelo debe ser nulo en GET");
        }

        [TestMethod]
        public void Crear_POST_ModeloValido_RetornaVistaConMensajeExito()
        {
            // Arrange
            var representante = _representanteValido;
            _controller.ModelState.Clear(); // Simular ModelState válido

            // Act
            var result = _controller.Crear(representante) as ViewResult;

            // Assert
            Assert.IsNotNull(result, "Debe retornar una vista");
            Assert.IsNotNull(_controller.TempData["Mensaje"], "Debe haber un mensaje de éxito");
            Assert.AreEqual("success", _controller.TempData["TipoMensaje"], "El tipo de mensaje debe ser 'success'");
        }

        [TestMethod]
        public void Crear_POST_ModeloInvalido_RetornaVistaNuevamente()
        {
            // Arrange
            var representante = new RepresentanteVentas(); // Modelo inválido
            _controller.ModelState.AddModelError("Nombre", "El nombre es obligatorio");

            // Act
            var result = _controller.Crear(representante) as ViewResult;

            // Assert
            Assert.IsNotNull(result, "Debe retornar una vista");
            Assert.IsNotNull(result.Model, "Debe retornar el modelo con errores");
            Assert.IsFalse(_controller.ModelState.IsValid, "ModelState debe ser inválido");
        }

        [TestMethod]
        public void Index_RetornaVistaConLista()
        {
            // Act
            var result = _controller.Index() as ViewResult;

            // Assert
            Assert.IsNotNull(result, "Debe retornar una vista");
            Assert.IsNotNull(result.Model, "Debe retornar un modelo");
        }

        [TestMethod]
        public void Estadisticas_RetornaJsonResult()
        {
            // Act
            var result = _controller.Estadisticas() as JsonResult;

            // Assert
            Assert.IsNotNull(result, "Debe retornar un JsonResult");
            Assert.IsNotNull(result.Value, "Debe tener un valor");
        }

        #endregion

        #region Pruebas de Validaciones de Negocio

        [TestMethod]
        public void ValidarEdadMinima_Edad18_EsValida()
        {
            // Arrange
            var representante = _representanteValido;
            representante.Edad = 18;

            // Act & Assert
            var context = new ValidationContext(representante);
            var results = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(representante, context, results, true);

            Assert.IsTrue(isValid, "Edad de 18 años debe ser válida");
        }

        [TestMethod]
        public void ValidarRangoCuota_CuotaCero_EsInvalida()
        {
            // Arrange
            var representante = _representanteValido;
            representante.Cuota = 0m;

            // Act & Assert
            var context = new ValidationContext(representante);
            var results = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(representante, context, results, true);

            Assert.IsFalse(isValid, "Cuota de 0 debe ser inválida");
        }

        [TestMethod]
        public void ValidarRangoVentas_VentasCero_EsValida()
        {
            // Arrange
            var representante = _representanteValido;
            representante.Ventas = 0m;

            // Act & Assert
            var context = new ValidationContext(representante);
            var results = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(representante, context, results, true);

            Assert.IsTrue(isValid, "Ventas de 0 debe ser válida");
        }

        #endregion

        [TestCleanup]
        public void Cleanup()
        {
            _controller?.Dispose();
        }
    }
}