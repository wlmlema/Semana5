using ejercicioS5.models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ejercicioS5.Repositories
{
    public class PersonRepository
    {
        string _dbPath;
        private SQLiteConnection _conn;
        public string Status { get; set; }

        public PersonRepository(string dbPath)
        {
            _dbPath = dbPath;
        }

        private void Init()
        {
            if (_conn is not null)
                return;
            _conn = new SQLiteConnection(_dbPath);
            _conn.CreateTable<Persona>();
        }

        // 1. AGREGAR
        public void AddNewPerson(string name)
        {
            try
            {
                Init();
                if (string.IsNullOrEmpty(name))
                    throw new Exception("El nombre es requerido");

                Persona person = new Persona() { Name = name };
                _conn.Insert(person);
                Status = "Dato Ingresado Correctamente";
            }
            catch (Exception ex)
            {
                Status = "ERROR: " + ex.Message;
            }
        }

        
        public List<Persona> GetAllperson()
        {
            try
            {
                Init();
                return _conn.Table<Persona>().ToList();
            }
            catch (Exception ex)
            {
                Status = "ERROR: " + ex.Message;
                return new List<Persona>();
            }
        }

       
        public Persona GetPersonById(int id)
        {
            try
            {
                Init();
                return _conn.Table<Persona>().FirstOrDefault(p => p.Id == id);
            }
            catch (Exception ex)
            {
                Status = "ERROR: " + ex.Message;
                return null;
            }
        }

        
        public void UpdatePerson(Persona persona)
        {
            try
            {
                Init();
                _conn.Update(persona);
                Status = "Persona Actualizada Correctamente";
            }
            catch (Exception ex)
            {
                Status = "ERROR: " + ex.Message;
            }
        }

        
        public void DeletePerson(int id)
        {
            try
            {
                Init();
                var person = _conn.Table<Persona>().FirstOrDefault(p => p.Id == id);
                if (person != null)
                {
                    _conn.Delete(person);
                    Status = "Persona Eliminada Correctamente";
                }
                else
                {
                    Status = "Persona no encontrada";
                }
            }
            catch (Exception ex)
            {
                Status = "ERROR: " + ex.Message;
            }
        }
    }
}