using ConsoleApp2;
using System;
using System.Collections.Generic;

namespace ConsoleApp2
{
    public class Propiedad // Asignamos los atributos del class propiedad, agregamos la Dirección
    {
        private static int ultimoIdGenerado = 0; //Contador

        public int IDPropiedad;
        public string Direccion;
        public string TipoEstablecimiento;
        public int CantAmbientes;
        public int CantMetrosCuadrados;
        public double PrecioBase;
        public double PrecioFinal;
        public bool FueVendida; // DEFINO los atributos

        // esto implica que en vendedor, usemos propiedad1.PrecioFinal=x y otra linea que diga propiedad1.FueVendida = true

        public Propiedad(string dir, string tipo, int amb, int m2, double pbase)
        {
            ultimoIdGenerado++;
            IDPropiedad = ultimoIdGenerado;
            Direccion = dir;
            TipoEstablecimiento = tipo;
            CantAmbientes = amb;
            CantMetrosCuadrados = m2;
            PrecioBase = pbase;
            PrecioFinal = 0.0001;
            FueVendida = false;
        }//Defino el constructor
    }

    public class Vendedor
    {
       
        virtual public void ModificarPropiedad(int idBuscado, double precioFinalIngresado, List<Propiedad> listaAlta, List<Propiedad> listaVendidas)
        {
            Propiedad? propiedadEncontrada = null; // Variable auxiliar

           
            foreach (Propiedad p in listaAlta)
            {
                if (p.IDPropiedad == idBuscado)
                {
                    propiedadEncontrada = p; // Guardamos la referencia.
                    break; 
                }
            }

         

            // Validaciones: existe?
            if (propiedadEncontrada == null)
            {
                Console.WriteLine($"Error: No se encontró una propiedad con el ID {idBuscado} en la lista de altas.");
                return;
            }

            // si está en listaAlta no debería estar vendida, pero mantenemos la validación extra
            if (propiedadEncontrada.FueVendida)
            {
                Console.WriteLine("Error: Esta propiedad ya figura como vendida.");
                return;
            }

            // Regla de negocio (precio final entre el 80 al 120% del precio base)
            double precioMin = propiedadEncontrada.PrecioBase * 0.80;
            double precioMax = propiedadEncontrada.PrecioBase * 1.20;

            if (precioFinalIngresado < precioMin || precioFinalIngresado > precioMax)
            {
                Console.WriteLine($"Error: El precio ${precioFinalIngresado} está fuera del rango permitido (${precioMin} - ${precioMax}).");
                return;
            }

            // Venta
            propiedadEncontrada.PrecioFinal = precioFinalIngresado;
            propiedadEncontrada.FueVendida = true;

            // Movemos desde la lista de alta a la lista de vendidas
            listaVendidas.Add(propiedadEncontrada); 
            listaAlta.Remove(propiedadEncontrada);  

           
            Console.WriteLine("¡Propiedad vendida y transferida a la lista de Vendidas con éxito!");
        }
    } 




    }

    // Conceptualmente el Ejecutivo hereda de Vendedor - método ModificarPropiedad()
    public class Ejecutivo : Vendedor
    {
       
        public void AltaPropiedad(List<Propiedad> ListaDondeGuardar)
        {
            
            Console.WriteLine("Alta de Nueva Propiedad");

            // Pedimos los datos al usuario

            string dir = Auxiliar.PedirStringNoVacio("Ingrese la dirección: ");
            string tipo = Auxiliar.PedirTipoEstablecimiento("Ingrese tipo (casa, depto, ph, local): ");
            int amb = Auxiliar.PedirCantAmbientes("Ingrese cantidad de ambientes (1-4): ");

            int m2 = Auxiliar.pedirnumpos("Ingrese los metros cuadrados de la propiedad: ");
            double pbase = Auxiliar.PedirNumeroDecimalPositivo("Ingrese un precio base mayor a cero: ");

         

            Propiedad nuevaPropiedad = new Propiedad(dir, tipo, amb, m2, pbase);

       
            ListaDondeGuardar.Add(nuevaPropiedad);
       

      

            Console.WriteLine($"Propiedad creada con éxito, su ID es: {nuevaPropiedad.IDPropiedad}");
        }


    
    public override void ModificarPropiedad(int idBuscado, double precioFinalIgnorado, List<Propiedad> listaDisponibles, List<Propiedad> listaIgnorada)
    {
        Propiedad? propiedadAModificar = null;

        // Usamos foreach para encontrar la propiedad a modificar
        foreach (Propiedad p in listaDisponibles)
        {
            if (p.IDPropiedad == idBuscado)
            {
                propiedadAModificar = p;
                break;
            }
        }

        // Existe?
        if (propiedadAModificar == null)
        {
            Console.WriteLine($"Error: No se encontró la propiedad con el ID {idBuscado} en la lista de disponibles.");
            return;
        }

        // Por seguridad, vemos si ya fue vendida
        if (propiedadAModificar.FueVendida)
        {
            Console.WriteLine("Error: Esta propiedad figura como vendida; no es posible modificarla.");
            return;
        }

        // Menu para modificar
        Console.WriteLine($"--- Modificando Propiedad ID: {idBuscado} ---");
        Console.WriteLine($"1 - Dirección (Actual: {propiedadAModificar.Direccion})");
        Console.WriteLine($"2 - Tipo (Actual: {propiedadAModificar.TipoEstablecimiento})");
        Console.WriteLine($"3 - Ambientes (Actual: {propiedadAModificar.CantAmbientes})");
        Console.WriteLine($"4 - Metros Cuadrados (Actual: {propiedadAModificar.CantMetrosCuadrados})");
        Console.WriteLine($"5 - Precio Base (Actual: ${propiedadAModificar.PrecioBase})");
        Console.WriteLine("0 - Cancelar");

        int opcion = Auxiliar.pedirnum("Seleccione una opción: ");

        switch (opcion)
        {
            case 1:
                string nuevaDir = Auxiliar.PedirStringNoVacio("Ingrese nueva dirección: ");
                propiedadAModificar.Direccion = nuevaDir; 
                break;

            case 2:
                string nuevoTipo = Auxiliar.PedirTipoEstablecimiento("Ingrese tipo (casa, depto, ph, local): ");
                propiedadAModificar.TipoEstablecimiento = nuevoTipo;
                break;

            case 3:
                int nuevosAmb = Auxiliar.PedirCantAmbientes("Ingrese cantidad de ambientes (1-4): ");
                propiedadAModificar.CantAmbientes = nuevosAmb;
                break;

            case 4:
                int nuevosM2 = Auxiliar.pedirnumpos("Ingrese nuevos metros cuadrados: ");
                propiedadAModificar.CantMetrosCuadrados = nuevosM2;
                break;

            case 5: // LÓGICA DE INFLACIÓN
                double nuevoPBase = Auxiliar.PedirNumeroDecimalPositivo("Ingrese nuevo Precio Base mayor a cero: ");

                    // El Ejecutivo solo puede SUBIR el precio.
                if (nuevoPBase < propiedadAModificar.PrecioBase)
                    {
                        Console.WriteLine("Error: Por política de la empresa (inflación), el Ejecutivo NO puede bajar el precio base.");
                        return; // Salimos sin modificar nada
                    }

                    propiedadAModificar.PrecioBase = nuevoPBase;
                    break;

                case 0:
                    Console.WriteLine("Modificación cancelada.");
                    return;

                default:
                    Console.WriteLine("Opción no válida.");
                    return;
                }

                
                Console.WriteLine("¡Propiedad actualizada con éxito!");
        }
    }

    public class Duenio : Ejecutivo
    {
    
    public override void ModificarPropiedad(int idBuscado, double precioFinalIgnorado, List<Propiedad> listaDisponibles, List<Propiedad> listaIgnorada)
    {
        Propiedad? propiedadAModificar = null;

        
        foreach (Propiedad p in listaDisponibles)
        {
            if (p.IDPropiedad == idBuscado)
            {
                propiedadAModificar = p; 
                break;
            }
        }

        // Validaciones
        if (propiedadAModificar == null)
        {
            Console.WriteLine($"Error: No hay una propiedad de alta con el ID {idBuscado}.");
            return;
        }

        if (propiedadAModificar.FueVendida)
        {
            Console.WriteLine("Error: Esta propiedad ya ha sido vendida, no se puede editar.");
            return;
        }

        // Menu para modificar
        Console.WriteLine($"--- Modificando Propiedad ID: {idBuscado} (Modo Dueño) ---");
        Console.WriteLine($"1 - Dirección (Actual: {propiedadAModificar.Direccion})"); 
        Console.WriteLine($"2 - Tipo (Actual: {propiedadAModificar.TipoEstablecimiento})");
        Console.WriteLine($"3 - Ambientes (Actual: {propiedadAModificar.CantAmbientes})");
        Console.WriteLine($"4 - Metros cuadrados (Actual: {propiedadAModificar.CantMetrosCuadrados})");
        Console.WriteLine($"5 - Precio base (Actual: ${propiedadAModificar.PrecioBase})");
        Console.WriteLine("0 - Cancelar");

        int opcion = Auxiliar.pedirnum("Seleccione una opción: ");

        switch (opcion)
        {
            case 1:
                propiedadAModificar.Direccion = Auxiliar.PedirStringNoVacio("Ingrese nueva Dirección: ");
                break;

            case 2:
                propiedadAModificar.TipoEstablecimiento = Auxiliar.PedirTipoEstablecimiento("Ingrese Tipo (casa, depto, ph, local): ");
                break;

            case 3:
                propiedadAModificar.CantAmbientes = Auxiliar.PedirCantAmbientes("Ingrese Cantidad de Ambientes (1-4): ");
                break;

            case 4:
                propiedadAModificar.CantMetrosCuadrados = Auxiliar.pedirnumpos("Ingrese nuevos Metros Cuadrados: ");
                break;

            case 5: 
                double nuevoPBase = Auxiliar.PedirNumeroDecimalPositivo("Ingrese nuevo Precio Base mayor a cero: ");

              
                // El dueño puede bajar y subir el precio si quiere.
                propiedadAModificar.PrecioBase = nuevoPBase;
                break;

            case 0:
                Console.WriteLine("Modificación cancelada.");
                return;

            default:
                Console.WriteLine("Opción no válida.");
                return;
        }

        

        Console.WriteLine("¡Propiedad modificada exitosamente!");
    }

    
    public void EliminarPropiedad(int idBuscado, List<Propiedad> listaAlta, List<Propiedad> listaEliminadas)
    {
        Propiedad? propiedadAEliminar = null;

      
        foreach (Propiedad p in listaAlta)
        {
            if (p.IDPropiedad == idBuscado)
            {
                propiedadAEliminar = p; 
                break;
            }
        }

    
        if (propiedadAEliminar == null)
        {
            Console.WriteLine($"Error: No existe una propiedad disponible con el ID {idBuscado}.");
            return;
        }

      
        if (propiedadAEliminar.FueVendida)
        {
            Console.WriteLine("Error: Esta propiedad figura como vendida, no se puede eliminar (debe ir por auditoría).");
            return;
        }

        
        listaEliminadas.Add(propiedadAEliminar);

        
        listaAlta.Remove(propiedadAEliminar);

        Console.WriteLine($"La propiedad ID {idBuscado} fue eliminada y archivada exitosamente.");
    }
}


    public class AnalistaContable
    {
    
    public void EmitirInformes(List<Propiedad> listaAlta, List<Propiedad> listaVendidas, List<Propiedad> listaEliminadas)
    {
        Console.Clear();
        Console.WriteLine("=== PANTALLA DE INFORMES CONTABLES ===");
        Console.WriteLine("1. Emitir informe de ganancias (Sobre ventas)");
        Console.WriteLine("2. Emitir informe de stock (Propiedades disponibles)");
        Console.WriteLine("0. Volver al menú principal");

        int opcion = Auxiliar.pedirnum("Seleccione un informe: ");

        switch (opcion)
        {
            // Informe de ganancias y cantidad de propiedades vendidas
            case 1:
                {
                    Console.WriteLine("\n--- INFORME DE GANANCIAS POR VENTAS ---");

                  
                    int cantidadVendidas = listaVendidas.Count;
                    Console.WriteLine($"Cantidad de propiedades vendidas: {cantidadVendidas}");

                    if (cantidadVendidas == 0)
                    {
                        Console.WriteLine("Aún no hay ventas registradas.");
                        break;
                    }

                    double totalIngresado = 0;
                    double totalCostos = 0;

                   
                    foreach (Propiedad vendida in listaVendidas)
                    {
                        totalIngresado += vendida.PrecioFinal;
                        totalCostos += vendida.PrecioBase; 
                    }

                    Console.WriteLine($"Total de capital ingresado (Facturación): ${totalIngresado}");

                    double totalGanancias = totalIngresado - totalCostos;
                    Console.WriteLine($"Total de ganancias netas (Ingresos - Costo Base): ${totalGanancias}");

                    // Pausa para leer
                    Console.WriteLine("Presione una tecla para continuar...");
                    Console.ReadKey();
                    break;
                }

            // Informe de stock de propiedades disponibles
            case 2:
                {
                    Console.WriteLine("\n--- INFORME DE CANTIDAD DE PROPIEDADES ---");

                    Console.WriteLine($"Cantidad de propiedades DISPONIBLES: {listaAlta.Count}");
                    Console.WriteLine($"Cantidad de propiedades VENDIDAS: {listaVendidas.Count}");
                    Console.WriteLine($"Cantidad de propiedades ELIMINADAS: {listaEliminadas.Count}");
                    Console.WriteLine("-----------------------------------------");

                    int countCasa = 0, countDepto = 0, countPH = 0, countLocal = 0;
                    int count1Amb = 0, count2Amb = 0, count3Amb = 0, count4Amb = 0;

                    
                    foreach (Propiedad p in listaAlta)
                    {
                        
                        switch (p.TipoEstablecimiento.ToLower()) 
                        {
                            case "casa": countCasa++; break;
                            case "depto": countDepto++; break;
                            case "ph": countPH++; break;
                            case "local": countLocal++; break;
                        }

                       
                        switch (p.CantAmbientes)
                        {
                            case 1: count1Amb++; break;
                            case 2: count2Amb++; break;
                            case 3: count3Amb++; break;
                            case 4: count4Amb++; break;
                        }
                    }

                    Console.WriteLine("DESGLOSE DE PROPIEDADES DISPONIBLES:");
                    Console.WriteLine("Por Tipo:");
                    Console.WriteLine($"  > Casas: {countCasa}");
                    Console.WriteLine($"  > Deptos: {countDepto}");
                    Console.WriteLine($"  > PH: {countPH}");
                    Console.WriteLine($"  > Locales: {countLocal}");

                    Console.WriteLine("\nPor Ambientes:");
                    Console.WriteLine($"  > 1 Ambiente: {count1Amb}");
                    Console.WriteLine($"  > 2 Ambientes: {count2Amb}");
                    Console.WriteLine($"  > 3 Ambientes: {count3Amb}");
                    Console.WriteLine($"  > 4 Ambientes: {count4Amb}");

                    Console.WriteLine("Presione una tecla para continuar...");
                    Console.ReadKey();
                    break;
                }

            case 0:
                Console.WriteLine("Volviendo...");
                break;

            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }

}
    
    public class Auxiliar
    {
        public static int pedirnum(string mensaje)
        {
            int num;
            Console.WriteLine(mensaje);
            while (!int.TryParse(Console.ReadLine(), out num))
            {

                Console.WriteLine("No elegiste un numero. A volver a intentar.");

            }
            ;

            return num;
        }

        public static int pedirnumpos(string mensaje)
        {
            int num;
            do
            {
                num = pedirnum(mensaje);
                if (num <= 0)
                {
                    Console.WriteLine("Error: El número debe ser positivo (mayor a 0).");
                }
            } while (num <= 0);
            return num;
        }
        public static double pedirnumdecimal(string mensaje)
        {
            double numerodecimal;
            Console.WriteLine(mensaje);
            while (!double.TryParse(Console.ReadLine(), out numerodecimal))
            {

                Console.WriteLine("No elegiste un numero decimal. A volver a intentar.");

            }
            ;

            return numerodecimal;
        }
        public static string PedirStringNoVacio(string mensaje)
        {
            string? input;
            do
            {
                Console.Write(mensaje);
                input = Console.ReadLine();

                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("Error: Este campo no puede quedar vacío.");
                }

            } while (string.IsNullOrEmpty(input));

            return input;
        }

        public static double PedirNumeroDecimalPositivo(string mensaje)
        {
            double num;
            do
            {

                num = pedirnumdecimal(mensaje);


                if (num <= 0)
                {
                    Console.WriteLine("Error: El número debe ser positivo (mayor a 0).");
                }

            } while (num <= 0);

            return num;
        }

        public static string PedirTipoEstablecimiento(string mensaje)
        {
            string tipo;
            bool esValido;

            do
            {

                tipo = PedirStringNoVacio(mensaje);


                if (tipo == "casa" || tipo == "depto" || tipo == "ph" || tipo == "local")
                {
                    esValido = true;
                }
                else
                {

                    Console.WriteLine("Error: El tipo debe ser 'casa', 'depto', 'ph' o 'local'.");
                    esValido = false;
                }

            } while (esValido == false);

            return tipo;
        }


        public static int PedirCantAmbientes(string mensaje)
        {
            int amb;
            while (true)
            {

                amb = pedirnumpos(mensaje);

                if (amb >= 1 && amb <= 4)
                {
                    return amb;
                }
                else
                {
                    Console.WriteLine("Error: La cantidad de ambientes debe ser 1, 2, 3 o 4.");
                }
            }
        }
    }

    public class Program
    {
   
    public static void Main()
    {
        // Creamos las listas para almacenar las propiedades
        List<Propiedad> ListaPropiedadesAlta = new List<Propiedad>();
        List<Propiedad> ListaPropiedadesVendidas = new List<Propiedad>();
        List<Propiedad> ListaPropiedadesEliminadas = new List<Propiedad>();

        // Creamos objetos de las clases
        Duenio duenio = new Duenio();
        Ejecutivo ejecutivo = new Ejecutivo();
        Vendedor vendedor = new Vendedor();
        AnalistaContable analista = new AnalistaContable();

        bool SeEjecuta = true;

        // Menu principal
        do
        {
            Console.Clear();
            Console.WriteLine("=== SISTEMA CINCODÉ (Versión Listas) ===");
            Console.WriteLine("Por favor, seleccione su rol:");
            Console.WriteLine("1. Dueño");
            Console.WriteLine("2. Ejecutivo");
            Console.WriteLine("3. Vendedor");
            Console.WriteLine("4. Analista Contable");
            Console.WriteLine("0. Salir del Sistema");

            int rolOpcion = Auxiliar.pedirnum("Seleccione una opción: ");

            switch (rolOpcion)
            {
                // --- ROL DUEÑO ---
                case 1:
                    {
                        bool duenioActivo = true;
                        do
                        {
                            Console.Clear();
                            Console.WriteLine("ROL: DUEÑO.-");
                            Console.WriteLine("1. Dar de alta una propiedad");
                            Console.WriteLine("2. Modificar datos de una propiedad");
                            Console.WriteLine("3. Eliminar una propiedad");
                            Console.WriteLine("0. Volver");

                            int accion = Auxiliar.pedirnum("Seleccione una opción: ");

                            switch (accion)
                            {
                                case 1: // ALTA
                                        
                                    duenio.AltaPropiedad(ListaPropiedadesAlta);
                                    break;

                                case 2: 
                                    if (ListaPropiedadesAlta.Count == 0)
                                    {
                                        Console.WriteLine("Error: No hay propiedades cargadas para modificar.");
                                        break;
                                    }

                                   
                                    Console.WriteLine("\n--- Propiedades Disponibles para Modificar ---");
                                    foreach (Propiedad p in ListaPropiedadesAlta)
                                    {
                                        
                                        Console.WriteLine($" > ID: {p.IDPropiedad} | {p.Direccion} | ${p.PrecioBase}");
                                    }
                                    Console.WriteLine("----------------------------------------------");

                                   
                                    int idMod = Auxiliar.pedirnumpos("Ingrese el ID de la propiedad a modificar: ");

                                    duenio.ModificarPropiedad(idMod, 0, ListaPropiedadesAlta, ListaPropiedadesVendidas);
                                    break;

                                case 3: 
                                    if (ListaPropiedadesAlta.Count == 0)
                                    {
                                        Console.WriteLine("Error: No hay propiedades para eliminar.");
                                        break;
                                    }

                                    int idDel = Auxiliar.pedirnumpos("Ingrese el ID de la propiedad a eliminar: ");
                                    
                                    duenio.EliminarPropiedad(idDel, ListaPropiedadesAlta, ListaPropiedadesEliminadas);
                                    break;

                                case 0:
                                    duenioActivo = false;
                                    break;
                                default:
                                    Console.WriteLine("Opción inválida.");
                                    break;
                            }
                            Console.WriteLine("Presione una tecla para continuar...");
                            Console.ReadKey();

                        } while (duenioActivo);
                        break;
                    }

                    //Metodo para sumar dos numeros

                // --- ROL EJECUTIVO ---
                case 2:
                    {
                        bool ejecutivoActivo = true;
                        do
                        {
                            Console.Clear();
                            Console.WriteLine("ROL: EJECUTIVO.-");
                            Console.WriteLine("1. Dar de alta una propiedad");
                            Console.WriteLine("2. Modificar datos de una propiedad");
                            Console.WriteLine("0. Volver");

                            int accion = Auxiliar.pedirnum("Seleccione una opción: ");

                            switch (accion)
                            {
                                case 1: // ALTA
                                    ejecutivo.AltaPropiedad(ListaPropiedadesAlta);
                                    break;

                                case 2: // MODIFICAR (EJECUTIVO)
                                    if (ListaPropiedadesAlta.Count == 0)
                                    {
                                        Console.WriteLine("Error: No hay propiedades cargadas.");
                                        break;
                                    }

                                    // UX MEJORADA: VISUALIZACIÓN PREVIA
                                    Console.WriteLine("\n--- Listado de Propiedades (Modo Ejecutivo) ---");
                                    foreach (Propiedad p in ListaPropiedadesAlta)
                                    {
                                        // El ejecutivo quizás necesita ver más el precio para saber si ajustarlo
                                        Console.WriteLine($"[ID: {p.IDPropiedad}] {p.Direccion} - Base: ${p.PrecioBase}");
                                    }
                                    Console.WriteLine("-----------------------------------------------");

                                    int idMod = Auxiliar.pedirnumpos("Ingrese el ID de la propiedad a modificar: ");

                                 
                                    ejecutivo.ModificarPropiedad(idMod, 0, ListaPropiedadesAlta, ListaPropiedadesVendidas);
                                    break;

                                case 0:
                                    ejecutivoActivo = false;
                                    break;
                                default:
                                    Console.WriteLine("Opción no válida.");
                                    break;
                            }
                            Console.WriteLine("Presione una tecla para continuar...");
                            Console.ReadKey();

                        } while (ejecutivoActivo);
                        break;
                    }

                case 3: // ROL VENDEDOR 
                    {
                        bool vendedorActivo = true;
                        do
                        {
                            Console.Clear();
                            Console.WriteLine("ROL: VENDEDOR.-");
                            Console.WriteLine("1. Vender una propiedad");
                            Console.WriteLine("0. Volver");

                            int accion = Auxiliar.pedirnum("Seleccione una opción: ");

                            switch (accion)
                            {
                                case 1: //Vender
                                    if (ListaPropiedadesAlta.Count == 0)
                                    {
                                        Console.WriteLine("Error: No hay propiedades en stock para vender.");
                                        break;
                                    }

                                    
                                    Console.WriteLine("\n--- Propiedades Disponibles para Venta ---");
                                    Console.Write("IDs encontrados: ");
                                    foreach (Propiedad p in ListaPropiedadesAlta)
                                    {
                                        // Mostramos: [ ID: Dirección ]
                                        Console.Write($"[{p.IDPropiedad}: {p.Direccion}] ");
                                    }
                                    Console.WriteLine("\n------------------------------------------");

                                   
                                    int idVender = Auxiliar.pedirnumpos("Ingrese el ID de la propiedad a vender: ");

                                    
                                    Propiedad? propSeleccionada = null;
                                    foreach (Propiedad p in ListaPropiedadesAlta)
                                    {
                                        if (p.IDPropiedad == idVender)
                                        {
                                            propSeleccionada = p;
                                            break;
                                        }
                                    }

                                  
                                    if (propSeleccionada == null)
                                    {
                                        Console.WriteLine($"Error: El ID {idVender} no existe en la lista de disponibles.");
                                        break;
                                    }

                                    
                                    double precioBase = propSeleccionada.PrecioBase;
                                    double min = precioBase * 0.80;
                                    double max = precioBase * 1.20;

                                    Console.WriteLine($"\n> Propiedad seleccionada: {propSeleccionada.Direccion}");
                                    Console.WriteLine($"> Precio Base: ${precioBase}");
                                    Console.WriteLine($"> RANGO PERMITIDO: ${min} - ${max} (Regla del 20%)");

                                   
                                    double precioVenta = Auxiliar.PedirNumeroDecimalPositivo("Ingrese el precio final de venta: ");

                                 
                                    vendedor.ModificarPropiedad(idVender, precioVenta, ListaPropiedadesAlta, ListaPropiedadesVendidas);
                                    break;

                                case 0:
                                    vendedorActivo = false;
                                    break;
                                default:
                                    Console.WriteLine("Opción no válida.");
                                    break;
                            }

                            if (vendedorActivo)
                            {
                                Console.WriteLine("\nPresione una tecla para continuar...");
                                Console.ReadKey();
                            }

                        } while (vendedorActivo);
                        break;
                    }

                // Rol del analista
                case 4:
                    {
                        bool analistaActivo = true;
                        do
                        {
                            
                            analista.EmitirInformes(ListaPropiedadesAlta, ListaPropiedadesVendidas, ListaPropiedadesEliminadas);

                         
                            Console.ReadKey();
                            analistaActivo = false;

                        } while (analistaActivo);
                        break;
                    }

                // --- SALIR ---
                case 0:
                    SeEjecuta = false;
                    Console.WriteLine("Saliendo del sistema...");
                    break;

                default:
                    Console.WriteLine("Opción de rol no válida.");
                    Console.ReadKey();
                    break;
            }
        } while (SeEjecuta);

        Console.WriteLine("Sistema cerrado. Gracias por usar CINCODÉ.");
        Console.ReadKey();
    }
}


