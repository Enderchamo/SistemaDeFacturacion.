using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SistemaDeFacturacion.Persistence
{
    public class JsonFileManager{

        public static void Guardar<T>(string rutaArchivo, List<T> datos){

            var opciones = new JsonSerializerOptions{

                WriteIndented = true
            };
            
            string json = JsonSerializer.Serialize(datos,opciones);
            File.WriteAllText(rutaArchivo,json);

        }

        public static List<T> Cargar<T>(string rutaArchivo){

            if(!File.Exists(rutaArchivo)){

                return new List<T>();
            }

            string json = File.ReadAllText(rutaArchivo);

            if  (string.IsNullOrWhiteSpace(json)){

                return new List<T>();
            }


            return JsonSerializer.Deserialize<List<T>>(json);

        }








    }
}