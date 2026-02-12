using Dapper;
using Microsoft.AspNetCore.DataProtection.XmlEncryption;
using Microsoft.AspNetCore.Mvc;
using mvc.Models;
using Npgsql;
using System.Data;

namespace mvc.Controllers
{
    public class PessoasController : Controller
    {

        private readonly string connectionString = "User ID=postgres;Password=1234;Host=localhost;Port=5432;Database=northwind";
        public IActionResult Index()
        {
            IDbConnection con;

            try
            {
                string selecaoQuery = "SELECT * FROM pessoas";
                con = new NpgsqlConnection(connectionString);
                con.Open();
                IEnumerable<Pessoas> ListaPessoas = con.Query<Pessoas>(selecaoQuery).ToList();
                return View(ListaPessoas);
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Pessoas pessoas)
        {
            if (ModelState.IsValid)
            {

                IDbConnection con;
                try
                {
                    string insercaoQuery = "INSERT INTO public.pessoas (nome, idade, peso) VALUES (@Nome, @Idade, @Peso)";

                    con = new NpgsqlConnection(connectionString);
                    con.Open();
                    con.Execute(insercaoQuery, pessoas);
                    con.Close();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }

            }
            return View(pessoas);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (id == 0)
                return NotFound();

            using var con = new NpgsqlConnection(connectionString);
            string sql = "SELECT * FROM pessoas WHERE pessoaid = @id";
            var pessoa = con.Query<Pessoas>(sql, new { id }).FirstOrDefault();

            if (pessoa == null)
                return NotFound();

            return View(pessoa);
        }




        [HttpPost]
        public IActionResult Edit(Pessoas pessoas)
        {
            if (ModelState.IsValid)
            {
                using var con = new NpgsqlConnection(connectionString);

                string atualizarQuery = "UPDATE pessoas SET nome=@Nome, idade=@Idade, peso=@Peso WHERE pessoaid=@pessoaid";
                con.Execute(atualizarQuery, new { pessoas.Nome, pessoas.Idade, pessoas.Peso, pessoaid = pessoas.pessoaid});


                con.Open();
                con.Execute(atualizarQuery, pessoas);
                con.Close();

                return RedirectToAction(nameof(Index));
            }

            return View(pessoas);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            using var con = new NpgsqlConnection(connectionString);
            string excluirQuery = "DELETE FROM pessoas WHERE pessoaid=@id";
            con.Open();
            con.Execute(excluirQuery, new { id });
            con.Close();
            return RedirectToAction(nameof(Index));
        }

    }


        }
