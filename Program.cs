using System;

namespace Parcial2
{
    public struct Propiedad // Asignamos los atributos del struct propiedad, agregamos la Dirección
    {
        public int IDPropiedad;
        public string Dirección;
        public string TipoEstablecimiento;
        public int CantAmbientes;
        public int CantMetrosCuadrados;
        public double PrecioBase;
        public double PrecioFinal;
        public bool FueVendida; // DEFINO los atributos

        // esto implica que en vendedor, usemos propiedad1.PrecioFinal=x y otra linea que diga propiedad1.FueVendida = true

        public Propiedad(int id, string dir, string tipo, int amb, int m2, double pbase)
        {
            IDPropiedad = id;
            Dirección = dir;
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
        // Defino el ModificarPropiedad que le corresponde al vendedor: modificar precio final + vender

        virtual public void ModificarPropiedad(int idBuscado, double precioFinalIngresado)
        {
            int indiceEncontrado = -1;

            // Buscamos la propiedad a modificar con un For
            for (int i = 0; i < Program.proximoIndiceLibre; i++)
            {
                if (Program.arrayPropiedades[i].IDPropiedad == idBuscado)
                {
                    indiceEncontrado = i;
                    break;
                }
            }

            // Validamos que se haya encontrado, si no se encontró quedará en su valor por defecto igual a -1, devuelve error, y sale
            if (indiceEncontrado == -1)
            {

                Console.WriteLine($"Error: No se encontró una propiedad con el ID {idBuscado}.");
                return;
            }


            Propiedad propiedadAModificar = Program.arrayPropiedades[indiceEncontrado];

            // Validamos que no se haya vendido
            if (propiedadAModificar.FueVendida == true)
            {
                Console.WriteLine("Error: Esta propiedad ya fue vendida anteriormente.");
                return;
            }

            // Validamos la regla de 80 a 120% del precio base como precio final
            double precioMin = propiedadAModificar.PrecioBase * 0.80;
            double precioMax = propiedadAModificar.PrecioBase * 1.20;

            if (precioFinalIngresado < precioMin || precioFinalIngresado > precioMax)
            {
                Console.WriteLine($"Error: El precio ${precioFinalIngresado} está fuera del rango permitido (${precioMin} - ${precioMax}).");
                return;
            }

            // Finalizamos la venta: aplicamos precio final y cambiamos el booleano a Fuevendida=true
            propiedadAModificar.PrecioFinal = precioFinalIngresado;
            propiedadAModificar.FueVendida = true;



            // Guardamos la propiedad vendida en el array de vendidas
            Program.arrayVendidas[Program.contadorVendidas] = propiedadAModificar;
            Program.contadorVendidas++;

            // Limpiamos el arrayPropiedades en ese índice porque fue vendido
            Program.arrayPropiedades[indiceEncontrado] = new Propiedad();

            Console.WriteLine("¡Propiedad vendida con éxito!");
        }




    }

    // Conceptualmente el Ejecutivo hereda de Vendedor (método ModificarPropiedad()
    public class Ejecutivo : Vendedor
    {

        public void AltaPropiedad()
        {
            // El programa maneja como maximo 100000 propiedades por un tema de memoria, verificamos que no se pase de los 100000
            if (Program.proximoIndiceLibre >= Program.arrayPropiedades.Length)
            {
                Console.WriteLine("Error: La base de datos de propiedades está llena. No se pueden agregar más.");
                return;
            }

            Console.WriteLine("Alta de Nueva Propiedad");

            // Pedimos los datos al usuario

            string dir = Auxiliar.PedirStringNoVacio("Ingrese la dirección: ");
            string tipo = Auxiliar.PedirTipoEstablecimiento("Ingrese tipo (casa, depto, ph, local): ");
            int amb = Auxiliar.PedirCantAmbientes("Ingrese cantidad de ambientes (1-4): ");

            int m2 = Auxiliar.pedirnumpos("Ingrese los metros cuadrados de la propiedad: ");
            double pbase = Auxiliar.PedirNumeroDecimalPositivo("Ingrese un precio base mayor a cero: ");

            // Asignamos el ID autonumérico
            int nuevoId = Program.proximoId;

            // Creamos una instancia/valor "nuevapropiedad". No seria un objeto porque Propiedad es un struct, no una clase
            Propiedad nuevaPropiedad = new Propiedad(nuevoId, dir, tipo, amb, m2, pbase);

            // La guardamos en el próximo índice libre del array
            Program.arrayPropiedades[Program.proximoIndiceLibre] = nuevaPropiedad;

            // Subimos los contadores, quedan listos para la próxima propiedad
            Program.proximoId++;
            Program.proximoIndiceLibre++;

            Console.WriteLine($"Propiedad creada con éxito, su ID es: {nuevoId}");
        }



        public override void ModificarPropiedad(int idBuscado, double precioFinalIngresado)
        {
            int indiceEncontrado = -1;

            // Recorro el array
            for (int i = 0; i < Program.proximoIndiceLibre; i++)
            {
                if (Program.arrayPropiedades[i].IDPropiedad == idBuscado)
                {
                    indiceEncontrado = i;
                    break;
                }
            }

            // Valido que existe
            if (indiceEncontrado == -1)
            {
                Console.WriteLine($"Error: No se encontró la propiedad con el ID {idBuscado}.");
                return;
            }


            Propiedad propiedadAModificar = Program.arrayPropiedades[indiceEncontrado];

            // Me aseguro que no haya sido vendida
            if (propiedadAModificar.FueVendida)
            {
                Console.WriteLine("Error: Esta propiedad ya fue vendida; no es posible modificarla");
                return;
            }

            // MENU para modificacion
            Console.WriteLine($"Estás modificando la propiedad ID: {idBuscado} ({propiedadAModificar.Dirección})");
            Console.WriteLine("Qué quiere modificar?");
            Console.WriteLine($"1 - Dirección (Actual: {propiedadAModificar.Dirección})");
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
                    propiedadAModificar.Dirección = nuevaDir;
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
                case 5: // Precio Base
                    double nuevoPBase = Auxiliar.PedirNumeroDecimalPositivo("Ingrese nuevo Precio Base mayor a cero: ");

                    // Nos aseguramos que el ejecutivo solo pueda aumentar el precio o dejarlo igual. No puede bajar el precio base
                    if (nuevoPBase < propiedadAModificar.PrecioBase)
                    {
                        Console.WriteLine("Error: El Ejecutivo solo puede aumentar o mantener el precio base, no puede reducirlo.");
                        return;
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

            // Escribimos todas las modificaciones en el array de propiedades
            Program.arrayPropiedades[indiceEncontrado] = propiedadAModificar;

            Console.WriteLine("¡Propiedad modificada con éxito!");
        }
    }

    public class Duenio : Ejecutivo
    {
        // El metodo ModificarPropiedad en Dueño va a ser parecido al de Ejecutivo, pero nos aseguramos que sí pueda aumentar el precio base
        //Puede reducir, dejar igual, o aumentar el precio base
        public override void ModificarPropiedad(int idBuscado, double precioFinalIngresado)
        {
            int indiceEncontrado = -1;


            for (int i = 0; i < Program.proximoIndiceLibre; i++)
            {
                if (Program.arrayPropiedades[i].IDPropiedad == idBuscado)
                {
                    indiceEncontrado = i;
                    break;
                }
            }


            if (indiceEncontrado == -1)
            {
                Console.WriteLine($"Error: No hay una propiedad de alta con el ID {idBuscado}.");
                return;
            }


            Propiedad propiedadAModificar = Program.arrayPropiedades[indiceEncontrado];


            if (propiedadAModificar.FueVendida)
            {
                Console.WriteLine("Error: Esta propiedad ya ha sido vendida, entonces no la podés modificar");
                return;
            }

            // MENU de modificacion
            Console.WriteLine($"Modificando la propiedad con ID: {idBuscado} ({propiedadAModificar.Dirección})");
            Console.WriteLine("Qué quiere modificar?");
            Console.WriteLine($"1 - Dirección (Actual: {propiedadAModificar.Dirección})");
            Console.WriteLine($"2 - Tipo (Actual: {propiedadAModificar.TipoEstablecimiento})");
            Console.WriteLine($"3 - Ambientes (Actual: {propiedadAModificar.CantAmbientes})");
            Console.WriteLine($"4 - Metros cuadrados (Actual: {propiedadAModificar.CantMetrosCuadrados})");
            Console.WriteLine($"5 - Precio base (Actual: ${propiedadAModificar.PrecioBase})");
            Console.WriteLine("0 - Cancelar");


            int opcion = Auxiliar.pedirnum("Seleccione una opción: ");


            switch (opcion)
            {
                case 1:
                    string nuevaDir = Auxiliar.PedirStringNoVacio("Ingrese nueva Dirección: ");
                    propiedadAModificar.Dirección = nuevaDir;
                    break;
                case 2:

                    string nuevoTipo = Auxiliar.PedirTipoEstablecimiento("Ingrese Tipo (casa, depto, ph, local): ");
                    propiedadAModificar.TipoEstablecimiento = nuevoTipo;
                    break;
                case 3:

                    int nuevosAmb = Auxiliar.PedirCantAmbientes("Ingrese Cantidad de Ambientes (1-4): ");


                    propiedadAModificar.CantAmbientes = nuevosAmb;
                    break;
                case 4:

                    int nuevosM2 = Auxiliar.pedirnumpos("Ingrese nuevos Metros Cuadrados: ");

                    propiedadAModificar.CantMetrosCuadrados = nuevosM2;
                    break;
                case 5: // Precio Base
                    double nuevoPBase = Auxiliar.PedirNumeroDecimalPositivo("Ingrese nuevo Precio Base mayor a cero: ");


                    // El Dueño puede poner cualquier precio.
                    propiedadAModificar.PrecioBase = nuevoPBase;
                    break;

                case 0:
                    Console.WriteLine("Modificación cancelada.");
                    return;
                default:
                    Console.WriteLine("Opción no válida.");
                    return;
            }

            // Guardamos la modificacion en el array de propiedades
            Program.arrayPropiedades[indiceEncontrado] = propiedadAModificar;

            Console.WriteLine("Esta propiedad fue modificada con exitosamente");
        }

        public void EliminarPropiedad(int idBuscado)
        {
            int indiceEncontrado = -1;

            // Aplicamos un for para buscar la propiedad que queremos eliminar
            for (int i = 0; i < Program.proximoIndiceLibre; i++)
            {
                if (Program.arrayPropiedades[i].IDPropiedad == idBuscado)
                {
                    indiceEncontrado = i;
                    break;
                }
            }

            // Nos aseguramos que exista de alta en el array de propiedades
            if (indiceEncontrado == -1)
            {
                Console.WriteLine($"Error: No existe una propiedad de alta con el ID {idBuscado}.");
                return;
            }


            Propiedad propiedadAEliminar = Program.arrayPropiedades[indiceEncontrado];

            // Agregamos un control que puede ser redundante: no se puede eliminar una propiedad que fue vendida
            // logicamente si fue vendida, no debería estar en el arrayPropiedades (de alta) porque el codigo anterior ya la sacó de ese array
            // y la puso en el arrayVendidas
            // lo agregamos por las dudas
            if (propiedadAEliminar.FueVendida)
            {
                Console.WriteLine("Error: Esta propiedad ya fue vendida, no se puede dar de baja.");
                return;
            }

            // Mandamos la propiedad eliminada al arrayDeBaja
            Program.arrayDeBaja[Program.contadorDeBaja] = propiedadAEliminar;
            Program.contadorDeBaja++;

            // Limpiamos el arrayPropiedades (de alta) para que esta propiedad eliminada ya no aparezca de alta
            Program.arrayPropiedades[indiceEncontrado] = new Propiedad();

            Console.WriteLine($"La propiedad ID {idBuscado} fue dada de baja / eliminada exitosamente");
        }
    }


    public class AnalistaContable
    {
        public void EmitirInformes()
        {
            // MENU para informes
            Console.WriteLine("Pantalla para emitir informes contables");
            Console.WriteLine("1. Emitir informe de ganancias");
            Console.WriteLine("2. Emitir informe de cantidad de propiedades");
            Console.WriteLine("0. Volver al menú principal");

            int opcion = Auxiliar.pedirnum("Seleccione un informe: ");


            switch (opcion)
            {
                // escribimos el codigo para el informe de ganancia en case 1, y el codigo para informe de cantidad en case 2
                case 1:
                    {
                        Console.WriteLine("INFORME DE GANANCIAS POR VENTAS");

                        int cantidadVendidas = Program.contadorVendidas;
                        Console.WriteLine($"Cantidad de propiedades vendidas: {cantidadVendidas}");

                        if (cantidadVendidas == 0)
                        {
                            Console.WriteLine("No hay ventas registradas para calcular ganancias.");
                            break;
                        }

                        double totalIngresado = 0;
                        double totalCostos = 0;

                        // Recorro el arrayVendidas y hago la suma del monto total, y el cálculo de ganancia (Suma de precios finales - Suma de Precios base)
                        // Se toma el precio base como costo
                        for (int i = 0; i < cantidadVendidas; i++)
                        {
                            Propiedad vendida = Program.arrayVendidas[i];
                            totalIngresado += vendida.PrecioFinal;
                            totalCostos += vendida.PrecioBase; // El costo es el Precio Base
                        }

                        Console.WriteLine($"Total de capital ingresado por ventas: ${totalIngresado}");

                        double totalGanancias = totalIngresado - totalCostos;
                        Console.WriteLine($"Total de ganancias adquiridas (Ingresos - Costos): {totalGanancias}");

                        break;
                    }

                // informe de cantidades de propiedades, clasificadas por ambientes y por tipo
                case 2:
                    {
                        Console.WriteLine("INFORME DE CANTIDAD DE PROPIEDADES");

                        // Contamos las propiedades que estan disponibles, es decir, si el elemento dentro del array tiene un ID distinto de 0
                        int cantidadDisponibles = 0;
                        for (int i = 0; i < Program.proximoIndiceLibre; i++)
                        {
                            if (Program.arrayPropiedades[i].IDPropiedad != 0)
                            {
                                cantidadDisponibles++;
                            }
                        }

                        Console.WriteLine($"Cantidad de propiedades Disponibles: {cantidadDisponibles}");
                        Console.WriteLine($"Cantidad de propiedades Vendidas: {Program.contadorVendidas}");
                        Console.WriteLine($"Cantidad de propiedades de Baja (Eliminadas): {Program.contadorDeBaja}");
                        Console.WriteLine("-----");
                        Console.WriteLine("-----");


                        // Conteo por tipo de propiedad y por cantidad de ambientes
                        int countCasa = 0, countDepto = 0, countPH = 0, countLocal = 0;
                        int count1Amb = 0, count2Amb = 0, count3Amb = 0, count4Amb = 0;

                        // Recorro todo el arrayPropiedades y, de las disponibles, sumo 1 a los contadores dependiendo del tipo de propiedad
                        for (int i = 0; i < Program.proximoIndiceLibre; i++)
                        {
                            Propiedad p = Program.arrayPropiedades[i];

                            if (p.IDPropiedad != 0)
                            {

                                switch (p.TipoEstablecimiento)
                                {
                                    case "casa": countCasa++; break;
                                    case "depto": countDepto++; break;
                                    case "ph": countPH++; break;
                                    case "local": countLocal++; break;
                                }
                                // Contar por Ambientes
                                switch (p.CantAmbientes)
                                {
                                    case 1: count1Amb++; break;
                                    case 2: count2Amb++; break;
                                    case 3: count3Amb++; break;
                                    case 4: count4Amb++; break;
                                }
                            }
                        }

                        Console.WriteLine("Desglose de Propiedades DISPONIBLES.-");
                        Console.WriteLine("Por Tipo:");
                        Console.WriteLine($"  Casas: {countCasa}");
                        Console.WriteLine($"  Deptos: {countDepto}");
                        Console.WriteLine($"  PH: {countPH}");
                        Console.WriteLine($"  Locales: {countLocal}");
                        Console.WriteLine("Por Ambientes:");
                        Console.WriteLine($"  1 Ambiente: {count1Amb}");
                        Console.WriteLine($"  2 Ambientes: {count2Amb}");
                        Console.WriteLine($"  3 Ambientes: {count3Amb}");
                        Console.WriteLine($"  4 Ambientes: {count4Amb}");

                        break;
                    }

                case 0:
                    Console.WriteLine("Volver al menu principal");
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
        //array de todas las propiedades
        public static Propiedad[] arrayPropiedades = new Propiedad[100000];

        //array de propiedades vendidas
        public static Propiedad[] arrayVendidas = new Propiedad[100000];

        // Array de propiedades de baja, es decir, eliminadas
        public static Propiedad[] arrayDeBaja = new Propiedad[100000];

        public static int contadorVendidas = 0;
        public static int contadorDeBaja = 0;
        public static int proximoId = 1;
        public static int proximoIndiceLibre = 0;
        public static void Main()
        {
            // Creamos objetos de estas clases para poder llamar a los metodos que diseñamos
            Duenio duenio = new Duenio();
            Ejecutivo ejecutivo = new Ejecutivo();
            Vendedor vendedor = new Vendedor();
            AnalistaContable analista = new AnalistaContable();

            bool SeEjecuta = true;

            // Do while para el menú principal de seleccion de roles
            do
            {
                // MENU de Seleccionar Rol
                Console.Clear();
                Console.WriteLine("BIENVENIDO AL SISTEMA CINCODÉ.-");
                Console.WriteLine("Por favor, seleccione su rol:");
                Console.WriteLine("1. Dueño");
                Console.WriteLine("2. Ejecutivo");
                Console.WriteLine("3. Vendedor");
                Console.WriteLine("4. Analista Contable");
                Console.WriteLine("0. Salir del Sistema");

                int rolOpcion = Auxiliar.pedirnum("Seleccione una opción: ");

                switch (rolOpcion)
                {
                    // MENÚ DUEÑO
                    case 1:
                        {
                            bool duenioActivo = true;
                            // Do while para el menu de dueño, con sus metodos
                            do
                            {
                                Console.Clear();
                                Console.WriteLine("ROL: DUEÑO.-");
                                Console.WriteLine("1. Dar de alta una propiedad");
                                Console.WriteLine("2. Modificar datos de una propiedad");
                                Console.WriteLine("3. Eliminar una propiedad");
                                Console.WriteLine("0. Volver (Cambiar de rol)");

                                int accion = Auxiliar.pedirnum("Seleccione una opción: ");

                                switch (accion)
                                {
                                    case 1:
                                        duenio.AltaPropiedad();
                                        break;
                                    case 2:
                                        {
                                            // Validamos que al modificar, la propiedad exista. Si existe, hacemos que muestre el rango de ID's para modificar
                                            if (Program.proximoIndiceLibre == 0)
                                            {
                                                Console.WriteLine("Error: No hay propiedades cargadas en el sistema.");
                                                break;
                                            }

                                            int ultimoIdValido = Program.proximoId - 1;
                                            Console.WriteLine($"IDs disponibles para modificar: (1 a {ultimoIdValido})");

                                            int idMod = Auxiliar.pedirnumpos("Ingrese el ID de la propiedad a modificar: ");
                                            duenio.ModificarPropiedad(idMod, 0);
                                            break;
                                        }
                                    case 3:
                                        {
                                            //   Validamos que al modificar, la propiedad exista
                                            if (Program.proximoIndiceLibre == 0)
                                            {
                                                Console.WriteLine("Error: No hay propiedades cargadas en el sistema.");
                                                break;
                                            }

                                            int ultimoIdValido = Program.proximoId - 1;
                                            Console.WriteLine($"IDs disponibles para modificar: (1 a {ultimoIdValido})");

                                            int idDel = Auxiliar.pedirnumpos("Ingrese el ID de la propiedad a eliminar: ");
                                            duenio.EliminarPropiedad(idDel);
                                            break;
                                        }
                                    case 0:
                                        duenioActivo = false;
                                        break;
                                    default:
                                        Console.WriteLine("Opción inválida, ingrese 1-Alta, 2-Modificar, 3-Elimnar, 0-Volver al menu anterior.");
                                        break;
                                }
                                // Agrego una pausa luego que termina el switch para que no se repita de inmediato el do while
                                // de esta manera, el usuario puede leer la pantalla (por ejemplo, el informe elegido) porque el 
                                // Console Readkey se lo solicita. Una vez que apreta la tecla, el bucle se repite y vuelve al inicio
                                // del bucle, que tiene un Console Clear.
                                // En resumen, sin el Console Readkey, no se podria leer (se borraria todo en 0.1 segundos)
                                Console.WriteLine("Presione cualquier tecla para continuar");
                                Console.ReadKey();

                            } while (duenioActivo);
                            break;
                        }

                    // Menu del Ejecutivo
                    case 2:
                        {
                            bool ejecutivoActivo = true;
                            // Do while para los metodos del Ejecutivo
                            do
                            {
                                Console.Clear();
                                Console.WriteLine("ROL: EJECUTIVO.-");
                                Console.WriteLine("1. Dar de alta una propiedad");
                                Console.WriteLine("2. Modificar datos de una propiedad");
                                Console.WriteLine("0. Volver (Cambiar de rol)");



                                int accion = Auxiliar.pedirnum("Seleccione una opción: ");

                                switch (accion)
                                {
                                    case 1:
                                        ejecutivo.AltaPropiedad();
                                        break;
                                    case 2:
                                        // Valido que existan propiedades
                                        if (Program.proximoIndiceLibre == 0)
                                        {
                                            Console.WriteLine("Error: No hay propiedades cargadas en el sistema.");
                                            break;
                                        }

                                        int ultimoIdValido = Program.proximoId - 1;
                                        Console.WriteLine($"IDs disponibles para modificar: (1 a {ultimoIdValido})");


                                        int idMod = Auxiliar.pedirnumpos("Ingrese el ID de la propiedad a modificar: ");

                                        // El 0 es un valor para rellenar el parametro, no lo utiliza el Ejecutivo ni el Dueño, es solo para el
                                        // precio final que establece solo el vendedor

                                        ejecutivo.ModificarPropiedad(idMod, 0);
                                        break;
                                    case 0:
                                        ejecutivoActivo = false;
                                        break;
                                    default:
                                        Console.WriteLine("Opción no válida.");
                                        break;
                                }
                                Console.WriteLine("Presione cualquier tecla para continuar");
                                Console.ReadKey();

                            } while (ejecutivoActivo);
                            break;
                        }

                    // Menu del vendedor
                    case 3:
                        {
                            bool vendedorActivo = true;
                            // Do while para el menú de Vendedor
                            do
                            {
                                Console.Clear();
                                Console.WriteLine("ROL: VENDEDOR.-");
                                Console.WriteLine("1. Vender una propiedad (Establecer Precio Final)");
                                Console.WriteLine("0. Volver (Cambiar de rol)");



                                int accion = Auxiliar.pedirnum("Seleccione una opción: ");

                                switch (accion)
                                {
                                    case 1:

                                        if (Program.proximoIndiceLibre == 0)
                                        {
                                            Console.WriteLine("Error: No hay propiedades cargadas en el sistema.");
                                            break;
                                        }

                                        int ultimoIdValido = Program.proximoId - 1;
                                        Console.WriteLine($"IDs disponibles para modificar: (1 a {ultimoIdValido})");


                                        int idVender = Auxiliar.pedirnumpos("Ingrese el ID de la propiedad a vender: ");

                                        // Recorremos el arrayPropiedades para buscar la propiedad a vender
                                        int indiceEncontrado = -1;
                                        for (int i = 0; i < Program.proximoIndiceLibre; i++)
                                        {
                                            if (Program.arrayPropiedades[i].IDPropiedad == idVender)
                                            {
                                                indiceEncontrado = i;
                                                break;
                                            }
                                        }

                                        // Salimos en caso que no exista esa propiedad en el array de altas
                                        if (indiceEncontrado == -1)
                                        {
                                            Console.WriteLine("Error: No se encontró una propiedad disponible con ese ID.");
                                            break;
                                        }

                                        // Traemos esa propiedad a vender y le mostramos al vendedor el rango de precios que puede elegir
                                        Propiedad prop = Program.arrayPropiedades[indiceEncontrado];

                                        double precioMin = prop.PrecioBase * 0.80;
                                        double precioMax = prop.PrecioBase * 1.20;
                                        Console.WriteLine($"-> AVISO: El precio base es ${prop.PrecioBase}.");
                                        Console.WriteLine($"   El precio final debe estar entre ${precioMin} y ${precioMax}.");



                                        double precioVenta = Auxiliar.PedirNumeroDecimalPositivo("Ingrese el precio final de venta: ");

                                        vendedor.ModificarPropiedad(idVender, precioVenta);
                                        break;
                                    case 0:
                                        vendedorActivo = false;
                                        break;
                                    default:
                                        Console.WriteLine("Opción no válida.");
                                        break;
                                }
                                Console.WriteLine("Presione cualquier tecla para continuar");
                                Console.ReadKey();

                            } while (vendedorActivo);
                            break;
                        }

                    // Menu del analista
                    case 4:
                        {
                            bool analistaActivo = true;
                            // Do while para el menu del analista
                            do
                            {
                                Console.Clear();
                                Console.WriteLine("ROL: ANALISTA CONTABLE.-");
                                Console.WriteLine("1. Emitir Informes");
                                Console.WriteLine("0. Volver (Cambiar de rol)");



                                int accion = Auxiliar.pedirnum("Seleccione una opción: ");

                                switch (accion)
                                {
                                    case 1:
                                        analista.EmitirInformes();
                                        break;
                                    case 0:
                                        analistaActivo = false;
                                        break;
                                    default:
                                        Console.WriteLine("Opción no válida.");
                                        break;
                                }
                                // Agrego una pausa luego que termina el switch para que no se repita de inmediato el do while
                                // de esta manera, el usuario puede leer la pantalla porque el 
                                // Console Readkey se lo solicita. Una vez que apreta la tecla, el bucle se repite y vuelve al inicio
                                // del bucle, que tiene un Console Clear.
                                // En resumen, sin el Console Readkey, no se podria leer (se borraria todo en 0.1 segundos)
                                Console.WriteLine("Presione cualquier tecla para continuar");
                                Console.ReadKey();

                            } while (analistaActivo);
                            break;
                        }

                    // Opcion de salir
                    case 0:
                        SeEjecuta = false;
                        Console.WriteLine("Saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("Opción de rol no válida. Presione una tecla.");
                        Console.ReadKey();
                        break;
                }
            } while (SeEjecuta); // Condición del bucle principal 'do-while'. Mientras SeEjecuta = true, el programa sigue corriendo

            Console.WriteLine("Sistema cerrado, muchas gracias por utilizar CINCODE. Presione cualquier tecla para salir");
            Console.ReadKey();
        }

    }
}