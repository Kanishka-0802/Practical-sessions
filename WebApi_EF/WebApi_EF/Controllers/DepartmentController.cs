using System.Linq;
using System.Net;
using System.Web.Http;
using System.Web.Http.Description;
using WebApi_EF.Models;
using System.Data.Entity.Infrastructure;

namespace WebApi_EF.Controllers
{
    public class DepartmentController : ApiController
    {
        private InfiniteEntities1 db = new InfiniteEntities1();

        // GET: api/Department
        public IQueryable<tblDepartment> GetDepartments()
        {
            return db.tblDepartments;
        }

        // GET: api/Department/5
        [ResponseType(typeof(tblDepartment))]
        public IHttpActionResult GetDepartment(int id)
        {
            var dept = db.tblDepartments.Find(id);
            if (dept == null)
                return NotFound();

            return Ok(dept);
        }

        // PUT: api/Department/5
        [ResponseType(typeof(void))]
        public IHttpActionResult PutDepartment(int id, tblDepartment dept)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != dept.deptid) 
                return BadRequest();

            db.Entry(dept).State = System.Data.Entity.EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DepartmentExists(id))
                    return NotFound();
                else
                    throw;
            }

            return StatusCode(HttpStatusCode.NoContent);
        }

        // POST: api/Department
        [HttpPost]
        public IHttpActionResult PostDepartment(tblDepartment dept)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            db.tblDepartments.Add(dept);
            db.SaveChanges();

            return Ok("Success");
        }

        // DELETE: api/Department/5
        [ResponseType(typeof(tblDepartment))]
        public IHttpActionResult DeleteDepartment(int id)
        {
            var dept = db.tblDepartments.Find(id);
            if (dept == null)
                return NotFound();

            db.tblDepartments.Remove(dept);
            db.SaveChanges();

            return Ok(dept);
        }

        private bool DepartmentExists(int id)
        {
            return db.tblDepartments.Count(e => e.deptid == id) > 0;
        }
    }
}
