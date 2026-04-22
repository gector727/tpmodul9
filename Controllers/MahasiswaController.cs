using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using tpmodul9_103082400004.Models;


namespace tpmodul9_103082400004.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class MahasiswaController : ControllerBase
    {
        private static List<Mahasiswa> dataMahasiswa = new List<Mahasiswa>
        {
            new Mahasiswa { Nama = "Muh Aqsa Sirojudin", Nim = "103082400004" },
            new Mahasiswa { Nama = "Muhammad Bhanu Fasha adhigana", Nim = "103082400002" }
        };

        [HttpGet]
        public IEnumerable<Mahasiswa> GetAll()
        {
            return dataMahasiswa;
        }

        [HttpGet("{index}")]
        public Mahasiswa GetByIndex(int index)
        {
            return dataMahasiswa[index];
        }

        [HttpPost]
        public void Post([FromBody] Mahasiswa mahasiswa)
        {
            dataMahasiswa.Add(mahasiswa);
        }

        [HttpDelete("{index}")]
        public void Delete(int index)
        {
            dataMahasiswa.RemoveAt(index);
        }
    }
}

