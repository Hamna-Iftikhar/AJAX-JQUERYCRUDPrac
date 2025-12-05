using AJAX_JQUERYCRUDPrac.Data;
using AJAX_JQUERYCRUDPrac.Models;
using Microsoft.AspNetCore.Mvc;



namespace AJAX_JQUERYCRUDPrac.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodosController : ControllerBase
    {
        // GET api/todos
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(InMemoryStore.Items);
        }

        // GET api/todos/{id}
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var item = InMemoryStore.Items.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        // POST api/todos
        [HttpPost]
        public IActionResult Create([FromBody] TodoItem model)
        {
            if (model == null) return BadRequest();
            model.Id = InMemoryStore.GetNextId();
            InMemoryStore.Items.Add(model);
            return Ok(model);
        }

        // PUT api/todos/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] TodoItem model)
        {
            if (model == null) return BadRequest();
            var item = InMemoryStore.Items.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();

            item.Name = model.Name;
            item.Age = model.Age;
            item.Designation = model.Designation;
            item.Done = model.Done;
            return Ok(item);
        }

        // DELETE api/todos/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var item = InMemoryStore.Items.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            InMemoryStore.Items.Remove(item);
            return Ok(new { success = true });
        }
    }
}
